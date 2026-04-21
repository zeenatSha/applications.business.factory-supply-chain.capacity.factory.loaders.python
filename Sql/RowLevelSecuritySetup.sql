USE [FCS_Factory_Data]
GO

/*
Role-based Row Level Security (RLS) for factory isolation.
- rls_F32 can access Factory = 'F32'
- rls_D1D can access Factory = 'D1D'
*/

-- 1) Create roles if they do not exist
IF DATABASE_PRINCIPAL_ID('rls_F32') IS NULL
    CREATE ROLE [rls_F32];
GO

IF DATABASE_PRINCIPAL_ID('rls_D1D') IS NULL
    CREATE ROLE [rls_D1D];
GO

/*
Add your AD users/groups to roles (examples):
ALTER ROLE [rls_F32] ADD MEMBER [DOMAIN\\F32_Group];
ALTER ROLE [rls_D1D] ADD MEMBER [DOMAIN\\D1D_Group];
*/

-- 2) Recreate policy + functions to keep script rerunnable
IF EXISTS (SELECT 1 FROM sys.security_policies WHERE name = 'FactoryRlsPolicy' AND schema_id = SCHEMA_ID('Security'))
BEGIN
    ALTER SECURITY POLICY [Security].[FactoryRlsPolicy] WITH (STATE = OFF);
    DROP SECURITY POLICY [Security].[FactoryRlsPolicy];
END
GO

IF OBJECT_ID('Security.fn_FactoryReadPredicate', 'IF') IS NOT NULL
    DROP FUNCTION Security.fn_FactoryReadPredicate;
GO

-- 3) Create security schema if missing
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Security')
    EXEC('CREATE SCHEMA [Security]');
GO

-- 4) Read predicate
CREATE FUNCTION Security.fn_FactoryReadPredicate(@Factory nvarchar(100))
RETURNS TABLE
WITH SCHEMABINDING
AS
RETURN
(
    SELECT 1 AS fn_result
    WHERE
        IS_MEMBER('db_owner') = 1
        OR (@Factory = N'F32' AND IS_MEMBER('rls_F32') = 1)
        OR (@Factory = N'D1D' AND IS_MEMBER('rls_D1D') = 1)
);
GO

-- 5) Attach read filter policy to all three datasets
CREATE SECURITY POLICY Security.FactoryRlsPolicy
ADD FILTER PREDICATE Security.fn_FactoryReadPredicate(Factory) ON dbo.FactoryToolMetrics,
ADD FILTER PREDICATE Security.fn_FactoryReadPredicate(Factory) ON dbo.FactoryProductMetrics,
ADD FILTER PREDICATE Security.fn_FactoryReadPredicate(Factory) ON dbo.FactoryDotCalcs
WITH (STATE = ON);
GO

-- 6) Grant read permission to roles (RLS still filters rows)
GRANT SELECT ON dbo.FactoryToolMetrics TO [rls_F32], [rls_D1D];
GRANT SELECT ON dbo.FactoryProductMetrics TO [rls_F32], [rls_D1D];
GRANT SELECT ON dbo.FactoryDotCalcs TO [rls_F32], [rls_D1D];
GO

-- 7) Explicitly deny writes for these roles
DENY INSERT, UPDATE, DELETE ON dbo.FactoryToolMetrics TO [rls_F32], [rls_D1D];
DENY INSERT, UPDATE, DELETE ON dbo.FactoryProductMetrics TO [rls_F32], [rls_D1D];
DENY INSERT, UPDATE, DELETE ON dbo.FactoryDotCalcs TO [rls_F32], [rls_D1D];

/*
8) Optional self-test block (safe for local validation)

Why this exists:
- If your own login is db_owner, your predicate currently allows all rows.
- This block creates test users WITHOUT LOGIN so you can validate RLS behavior reliably.

How to use:
1. Run this script section after policy creation.
2. Check printed/query results for each test user.
3. Keep or remove test users as needed.
*/

-- Create isolated test users (no server login required)
IF DATABASE_PRINCIPAL_ID('rls_test_f32') IS NULL
    CREATE USER [rls_test_f32] WITHOUT LOGIN;

IF DATABASE_PRINCIPAL_ID('rls_test_d1d') IS NULL
    CREATE USER [rls_test_d1d] WITHOUT LOGIN;
GO

-- Map each test user to exactly one role
ALTER ROLE [rls_F32] ADD MEMBER [rls_test_f32];
ALTER ROLE [rls_D1D] ADD MEMBER [rls_test_d1d];
GO

-- Test 1: F32 user should only see F32 rows
PRINT 'RLS Test 1 - Expect ONLY F32 rows';
EXECUTE AS USER = 'rls_test_f32';
SELECT DISTINCT Factory FROM dbo.FactoryToolMetrics ORDER BY Factory;
SELECT DISTINCT Factory FROM dbo.FactoryProductMetrics ORDER BY Factory;
SELECT DISTINCT Factory FROM dbo.FactoryDotCalcs ORDER BY Factory;
REVERT;
GO

-- Test 2: D1D user should only see D1D rows
PRINT 'RLS Test 2 - Expect ONLY D1D rows';
EXECUTE AS USER = 'rls_test_d1d';
SELECT DISTINCT Factory FROM dbo.FactoryToolMetrics ORDER BY Factory;
SELECT DISTINCT Factory FROM dbo.FactoryProductMetrics ORDER BY Factory;
SELECT DISTINCT Factory FROM dbo.FactoryDotCalcs ORDER BY Factory;
REVERT;
GO

/*
Optional cleanup (uncomment to remove test principals):
ALTER ROLE [rls_F32] DROP MEMBER [rls_test_f32];
ALTER ROLE [rls_D1D] DROP MEMBER [rls_test_d1d];
DROP USER [rls_test_f32];
DROP USER [rls_test_d1d];
*/
