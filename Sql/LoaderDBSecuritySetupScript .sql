/****** Script: Execute in case of Access issues  ******/
USE [FFCS_Custom_Data_Loader_Z_V1]; --Custom DB created
GO

-- Create user for your Windows account
CREATE USER [AMR\XXXX] FOR LOGIN [AMR\XYZ];
GO

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER [AMR\ XYZ];
ALTER ROLE db_datawriter ADD MEMBER [AMR\ XYZ];
ALTER ROLE db_ddladmin ADD MEMBER [AMR\ XYZ];
GO
