

USE [FCS_Factory_Data]
-- The defaults for Mor.ScheduleId, Mor.Latest, Analysis.Latest, Analysis.ScheduleId 
-- are defined in schema.sql (lines 770-776) and are required for the loader to work.

-- ScheduleTypes
INSERT [dbo].[ScheduleTypes] ([ScheduleId], [ScheduleName], [Frequency]) VALUES (1, N'Weekly', 1)
GO
INSERT [dbo].[ScheduleTypes] ([ScheduleId], [ScheduleName], [Frequency]) VALUES (2, N'Static', 0)
GO

-- MorTypes
INSERT [dbo].[MorTypes] ([TypeId], [TypeName], [Factories]) VALUES (1, N'Published', N'D1D;F32')
GO
INSERT [dbo].[MorTypes] ([TypeId], [TypeName], [Factories]) VALUES (2, N'TD Finance', N'D1D;F32')
GO
INSERT [dbo].[MorTypes] ([TypeId], [TypeName], [Factories]) VALUES (3, N'LTD LRP', N'D1D;F32')
GO
INSERT [dbo].[MorTypes] ([TypeId], [TypeName], [Factories]) VALUES (4, N'LTD WSA', N'D1D;F32')
GO

-- AnalysisTypes
INSERT [dbo].[AnalysisTypes] ([TypeId], [TypeName], [Factories], [ScheduleId]) VALUES (1, N'LTD LRP', N'D1D;F32', 1)
GO
INSERT [dbo].[AnalysisTypes] ([TypeId], [TypeName], [Factories], [ScheduleId]) VALUES (2, N'LTD WSA', N'D1D;F32', 2)
GO

-- FeedTypes (only the 3 data feeds needed for OTF)
INSERT [dbo].[FeedTypes] ([FeedId], [FeedName]) VALUES (1, N'FactoryToolMetrics')
GO

INSERT [dbo].[FeedTypes] ([FeedId], [FeedName]) VALUES (2, N'FactoryDotCalcs')

GO

INSERT [dbo].[FeedTypes] ([FeedId], [FeedName]) VALUES (3, N'FactoryProductMetrics')
GO

-- MorTypeProcess - only load processes 1278 and 1280
INSERT [dbo].[MorTypeProcess] ([TypeId], [Process]) VALUES (1, N'1278')
GO
INSERT [dbo].[MorTypeProcess] ([TypeId], [Process]) VALUES (1, N'1280')
GO

-- FactoryProcessInclude - factory specific process allowlist used by loader code
INSERT [dbo].[FactoryProcessInclude] ([Factory], [Process]) VALUES (N'D1D', N'1278')
GO
INSERT [dbo].[FactoryProcessInclude] ([Factory], [Process]) VALUES (N'D1D', N'1280')
GO
INSERT [dbo].[FactoryProcessInclude] ([Factory], [Process]) VALUES (N'F32', N'1278')
GO


-- AnalysisTypeFeedExcludes - exclude all analysis feeds EXCEPT FactoryToolMetrics (13), FactoryStepMetrics (14), FactoryDotCalcs (37)
-- LTD LRP (TypeId=1) excludes:
--Sample
-- INSERT [dbo].[AnalysisTypeFeedExcludes] ([TypeId], [FeedId]) VALUES (1, 12)  -- SharingRpa
-- GO