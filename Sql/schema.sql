/****** Object:  Table [dbo].[Analysis]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Analysis](
	[AnalysisId] [int] NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
	[MorId] [int] NOT NULL,
	[TypeId] [int] NOT NULL,
	[LastLoadDate] [datetime] NULL,
	[Status] [nvarchar](100) NULL,
	[Latest] [bit] NOT NULL,
	[ScheduleId] [int] NOT NULL,
 CONSTRAINT [PK_Analysis] PRIMARY KEY CLUSTERED 
(
	[AnalysisId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AnalysisTypeFeedExcludes]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AnalysisTypeFeedExcludes](
	[TypeId] [int] NOT NULL,
	[FeedId] [int] NOT NULL,
 CONSTRAINT [PK_AnalysisTypeFeedExcludes] PRIMARY KEY CLUSTERED 
(
	[TypeId] ASC,
	[FeedId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AnalysisTypes]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AnalysisTypes](
	[TypeId] [int] NOT NULL,
	[TypeName] [nvarchar](50) NOT NULL,
	[Factories] [nvarchar](50) NOT NULL,
	[ScheduleId] [int] NOT NULL,
 CONSTRAINT [PK_AnalysisTypes] PRIMARY KEY CLUSTERED 
(
	[TypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ClusterCcids]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClusterCcids](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Cluster] [nvarchar](100) NOT NULL,
	[Ccids] [nvarchar](250) NOT NULL,
	[NumberOfChambers] [tinyint] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DotCalcs]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DotCalcs](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ExcludeSteps]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ExcludeSteps](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [bit] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryExcludeSteps]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryDotCalcs](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryExcludeSteps]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryExcludeSteps](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [bit] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryProductMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryProductMetrics](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryStepMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryStepMetrics](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryStepSegments]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryStepSegments](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Segment] [nvarchar](100) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryToolMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryToolMetrics](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FactoryProcessInclude]    Script Date: 4/20/2026 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FactoryProcessInclude](
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_FactoryProcessInclude] PRIMARY KEY CLUSTERED 
(
	[Factory] ASC,
	[Process] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FeedStatus]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FeedStatus](
	[Id] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[FeedId] [int] NOT NULL,
	[Status] [nvarchar](100) NOT NULL,
	[LoadedDate] [datetime] NULL,
	[Message] [nvarchar](1000) NULL,
 CONSTRAINT [PK_FeedStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[Process] ASC,
	[Factory] ASC,
	[FeedId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FeedTypes]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FeedTypes](
	[FeedId] [int] NOT NULL,
	[FeedName] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_FeedTypes] PRIMARY KEY CLUSTERED 
(
	[FeedId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LrpEntityInv]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LrpEntityInv](
	[AnalysisId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Bldg] [nvarchar](100) NOT NULL,
	[Bay] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Entity] [nvarchar](100) NOT NULL,
	[Slot] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Date] [nvarchar](100) NOT NULL,
	[Value] [nvarchar](100) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LrpOutputs]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LrpOutputs](
	[AnalysisId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tools] [nvarchar](250) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Segment] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[Chamber] [nvarchar](100) NOT NULL,
	[SharingGroup] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LrpRpas]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LrpRpas](
	[AnalysisId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[FlowPosition] [nvarchar](100) NOT NULL,
	[Milestone] [nvarchar](100) NOT NULL,
	[ToolCategory] [nvarchar](100) NOT NULL,
	[Segment] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[Value] [nvarchar](100) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Mor]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Mor](
	[MorId] [int] NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
	[TypeId] [int] NOT NULL,
	[LastLoadDate] [datetime] NULL,
	[Status] [nvarchar](100) NULL,
	[Latest] [bit] NOT NULL,
	[ScheduleId] [int] NOT NULL,
 CONSTRAINT [PK_Mor] PRIMARY KEY CLUSTERED 
(
	[MorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MorTypeFeedExcludes]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MorTypeFeedExcludes](
	[TypeId] [int] NOT NULL,
	[FeedId] [int] NOT NULL,
 CONSTRAINT [PK_MorTypeFeedExcludes] PRIMARY KEY CLUSTERED 
(
	[TypeId] ASC,
	[FeedId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MorTypeProcess]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MorTypeProcess](
	[TypeId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_ProcessType] PRIMARY KEY CLUSTERED 
(
	[TypeId] ASC,
	[Process] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MorTypes]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MorTypes](
	[TypeId] [int] NOT NULL,
	[TypeName] [nvarchar](50) NOT NULL,
	[Factories] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_MorTypes] PRIMARY KEY CLUSTERED 
(
	[TypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PlanningTools]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PlanningTools](
	[MorId] [int] NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Processes] [nvarchar](250) NOT NULL,
	[Ceids] [nvarchar](100) NULL,
	[Category] [nvarchar](100) NOT NULL,
	[FlowPosition] [nvarchar](100) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PrimaryAltTools]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PrimaryAltTools](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[CalcType] [nvarchar](100) NOT NULL,
	[Alternative] [bit] NOT NULL,
	[ToolGroup] [nvarchar](250) NOT NULL,
	[ProductSensitive] [bit] NOT NULL,
	[EquipmentCost] [decimal](20, 5) NOT NULL,
	[Vfa] [decimal](20, 5) NOT NULL,
	[ApplyEdbMultiplier] [bit] NOT NULL,
	[UnitDollarPerKEquipPlusEdb] [decimal](20, 5) NOT NULL,
	[SpaceInSupport] [bit] NOT NULL,
	[CostInSupport] [bit] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Process]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Process](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dots] [nvarchar](100) NOT NULL,
	[PublishedDate] [datetime] NOT NULL,
	[DefaultTimePeriod] [nvarchar](10) NOT NULL,
	[EdbMultiplier] [decimal](20, 5) NOT NULL,
	[AmhsSpaceScalar] [decimal](20, 5) NOT NULL,
	[ToolSpaceScalar] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProcessFlow]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProcessFlow](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Layer] [nvarchar](100) NOT NULL,
	[Type] [nvarchar](100) NOT NULL,
	[Activity] [bit] NOT NULL,
	[MTS] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](100) NOT NULL,
	[OpId] [nvarchar](100) NOT NULL,
	[Dots] [nvarchar](150) NOT NULL,
	[PrimaryTools] [nvarchar](150) NOT NULL,
	[AltTools] [nvarchar](150) NOT NULL,
	[PrimaryClusters] [nvarchar](150) NOT NULL,
	[AltClusters] [nvarchar](150) NOT NULL,
	[Sequence] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductCalcs]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductCalcs](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductMetrics](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductMix]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductMix](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectExcludeSteps]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectExcludeSteps](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [bit] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectProductMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectProductMetrics](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Projects]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Projects](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Id] [nvarchar](100) NOT NULL,
	[Project] [nvarchar](250) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Entity] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[Processes] [nvarchar](100) NOT NULL,
	[ECD] [nvarchar](100) NOT NULL,
	[Status] [nvarchar](100) NOT NULL,
	[RiskLevel] [nvarchar](100) NOT NULL,
	[Owner] [nvarchar](150) NOT NULL,
	[Notes] [nvarchar](500) NOT NULL,
	[Comments] [nvarchar](250) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectStepMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectStepMetrics](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectToolMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectToolMetrics](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ScheduleTypes]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ScheduleTypes](
	[ScheduleId] [int] NOT NULL,
	[ScheduleName] [nvarchar](50) NOT NULL,
	[Frequency] [tinyint] NOT NULL,
 CONSTRAINT [PK_ScheduleTypes] PRIMARY KEY CLUSTERED 
(
	[ScheduleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SharingMatrix]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SharingMatrix](
	[MorId] [int] NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Processes] [nvarchar](150) NOT NULL,
	[Node] [nvarchar](100) NOT NULL,
	[Sharing] [nvarchar](100) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SharingRpa]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SharingRpa](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[SharingNode] [nvarchar](100) NOT NULL,
	[SharingStart] [nvarchar](100) NOT NULL,
	[PartialSharing] [nvarchar](250) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StepMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StepMetrics](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Step] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ToolMetrics]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ToolMetrics](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WeightedCalcs]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WeightedCalcs](
	[MorId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WsaEntityInv]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WsaEntityInv](
	[MorId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[ProcessGroup] [nvarchar](100) NOT NULL,
	[Entity] [nvarchar](100) NOT NULL DEFAULT '',
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL,
	[Chamber] [nvarchar](100) NOT NULL DEFAULT '',
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[WsaOutputs]    Script Date: 1/14/2025 1:23:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WsaOutputs](
	[AnalysisId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Dot] [nvarchar](100) NOT NULL,
	[Tools] [nvarchar](250) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Segment] [nvarchar](100) NOT NULL,
	[ProductGroup] [nvarchar](100) NOT NULL,
	[Chamber] [nvarchar](100) NOT NULL,
	[SharingGroup] [nvarchar](100) NOT NULL,
	[Metric] [nvarchar](100) NOT NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[Deviations]    Script Date: 2026-02-25 2:26:01 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Deviations](
	[AnalysisId] [int] NOT NULL,
	[Process] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[AdjustmentType] [nvarchar](100) NULL,
	[Status] [nvarchar](50) NULL,
	[ApprovalDate] [nvarchar](50) NULL,
	[ApprovedBy] [nvarchar](100) NULL,
	[Comment] [nvarchar](max) NULL,
	[TimePeriod] [nvarchar](10) NOT NULL,
	[Value] [decimal](20, 5) NOT NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

/****** Object:  Table [dbo].[EntityInvMap]    Script Date: 2026-02-25 1:54:11 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[EntityInvMap](
	[AnalysisId] [int] NOT NULL,
	[Factory] [varchar](100) NOT NULL,
	[Bldg] [varchar](50) NOT NULL,
	[Bay] [varchar](50) NOT NULL,
	[FuncArea] [varchar](100) NOT NULL,
	[Tool] [varchar](100) NOT NULL,
	[Entity] [varchar](100) NOT NULL,
	[Slot1] [varchar](50) NULL,
	[Slot2] [varchar](50) NULL,
	[Slot3] [varchar](50) NULL,
	[Slot4] [varchar](50) NULL,
	[Slot5] [varchar](50) NULL,
	[Slot6] [varchar](50) NULL,
	[Slot7] [varchar](50) NULL,
	[Slot8] [varchar](50) NULL,
	[UsageUp] [varchar](100) NULL,
	[DateUp] [varchar](50) NULL
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[FalloutInventory]    Script Date: 2026-02-25 1:54:37 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[FalloutInventory](
	[AnalysisId] [int] NOT NULL,
	[Factory] [nvarchar](100) NOT NULL,
	[Tool] [nvarchar](100) NOT NULL,
	[Entity] [nvarchar](100) NOT NULL,
	[FuncArea] [nvarchar](100) NOT NULL,
	[ProcessGroup] [nvarchar](100) NOT NULL,
	[FalloutCause] [nvarchar](200) NOT NULL
) ON [PRIMARY]
GO


ALTER TABLE [dbo].[Analysis] ADD  CONSTRAINT [DF_Analysis_Latest]  DEFAULT ((0)) FOR [Latest]
GO
ALTER TABLE [dbo].[Analysis] ADD  CONSTRAINT [DF_Analysis_ScheduleId]  DEFAULT ((1)) FOR [ScheduleId]
GO
ALTER TABLE [dbo].[Mor] ADD  CONSTRAINT [DF_Mor_Latest]  DEFAULT ((0)) FOR [Latest]
GO
ALTER TABLE [dbo].[Mor] ADD  CONSTRAINT [DF_Mor_ScheduleId]  DEFAULT ((1)) FOR [ScheduleId]
GO
ALTER TABLE [dbo].[MorTypes] ADD  DEFAULT ('D1D;D1X') FOR [Factories]
GO
USE [master]
GO
ALTER DATABASE [PtdFcs] SET  READ_WRITE 
GO
