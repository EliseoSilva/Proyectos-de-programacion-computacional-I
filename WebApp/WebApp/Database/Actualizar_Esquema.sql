IF OBJECT_ID(N'dbo.docentes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[docentes] (
        [IdDocente] INT IDENTITY (1, 1) NOT NULL,
        [codigo] CHAR (10) NOT NULL,
        [nombre] CHAR (100) NOT NULL,
        [direccion] CHAR (150) NULL,
        [telefono] CHAR (10) NULL,
        [email] CHAR (100) NULL,
        [escalafon] CHAR (25) NOT NULL,
        CONSTRAINT [PK_docentes] PRIMARY KEY CLUSTERED ([IdDocente] ASC)
    );
END
ELSE
BEGIN
    ALTER TABLE [dbo].[docentes] ALTER COLUMN [direccion] CHAR (150) NULL;
    ALTER TABLE [dbo].[docentes] ALTER COLUMN [email] CHAR (100) NULL;
END;

IF OBJECT_ID(N'dbo.periodos', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[periodos] (
        [idPeriodo] INT IDENTITY (1, 1) NOT NULL,
        [fecha] DATE NOT NULL,
        [periodo] CHAR (25) NOT NULL,
        CONSTRAINT [PK_periodos] PRIMARY KEY CLUSTERED ([idPeriodo] ASC)
    );
END;

IF OBJECT_ID(N'dbo.matricula', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[matricula] (
        [idMatricula] INT IDENTITY (1, 1) NOT NULL,
        [idAlumno] INT NOT NULL,
        [idPeriodo] INT NOT NULL,
        [fecha] DATE NOT NULL,
        CONSTRAINT [PK_matricula] PRIMARY KEY CLUSTERED ([idMatricula] ASC),
        CONSTRAINT [FK_matricula_alumnos] FOREIGN KEY ([idAlumno]) REFERENCES [dbo].[alumnos] ([idAlumno]),
        CONSTRAINT [FK_matricula_periodos] FOREIGN KEY ([idPeriodo]) REFERENCES [dbo].[periodos] ([idPeriodo])
    );
END;
