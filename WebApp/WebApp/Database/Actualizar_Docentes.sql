USE [db_webappacademica];
GO

IF OBJECT_ID(N'dbo.docentes', N'U') IS NULL
    THROW 50001, 'No existe la tabla dbo.docentes en db_webappacademica.', 1;
GO

ALTER TABLE [dbo].[docentes] ALTER COLUMN [direccion] CHAR (150) NULL;
ALTER TABLE [dbo].[docentes] ALTER COLUMN [email] CHAR (100) NULL;
GO
