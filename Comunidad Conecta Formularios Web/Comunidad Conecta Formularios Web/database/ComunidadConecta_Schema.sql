/*
    Comunidad Conecta
    Esquema de base de datos (sin datos personales)
    Origen: exportación de esquema de SQL Server Management Studio.

    Requisitos:
    - SQL Server 2019 o posterior recomendado.
    - Ejecutar este archivo en una instancia donde la base
      bd_comunidadconecta todavía no tenga las tablas creadas.

    Este archivo crea la base si no existe y crea las tablas,
    claves, índices, valores predeterminados y relaciones.
*/

IF DB_ID(N'bd_comunidadconecta') IS NULL
BEGIN
    CREATE DATABASE [bd_comunidadconecta];
END
GO

USE [bd_comunidadconecta]
GO

/****** Objeto: Table [dbo].[ACTIVIDADES] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ACTIVIDADES](
	[id_actividad] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NULL,
	[id_ubicacion] [int] NULL,
	[titulo] [varchar](100) NOT NULL,
	[descripcion] [varchar](500) NOT NULL,
	[fecha] [date] NOT NULL,
	[hora] [time](7) NOT NULL,
	[cupos] [int] NOT NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_actividad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[AYUDAS] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AYUDAS](
	[id_ayuda] [int] IDENTITY(1,1) NOT NULL,
	[id_solicitud] [int] NULL,
	[id_oferta] [int] NULL,
	[fecha] [datetime] NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_ayuda] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[CATEGORIAS] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CATEGORIAS](
	[id_categoria] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](50) NOT NULL,
	[descripcion] [varchar](150) NULL,
	[estado] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[id_categoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DONACIONES] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DONACIONES](
	[id_donacion] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NULL,
	[id_categoria] [int] NULL,
	[id_ubicacion] [int] NULL,
	[titulo] [varchar](100) NOT NULL,
	[descripcion] [varchar](500) NOT NULL,
	[fecha_publicacion] [datetime] NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_donacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[HABILIDADES] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HABILIDADES](
	[id_habilidad] [int] IDENTITY(1,1) NOT NULL,
	[nombre_habilidad] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_habilidad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[MASCOTAS] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MASCOTAS](
	[id_mascota] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NULL,
	[id_ubicacion] [int] NULL,
	[nombre] [varchar](50) NULL,
	[tipo] [varchar](30) NOT NULL,
	[raza] [varchar](50) NULL,
	[color] [varchar](50) NULL,
	[descripcion] [varchar](500) NULL,
	[foto] [varchar](255) NULL,
	[estado] [varchar](20) NULL,
	[fecha_reporte] [datetime] NULL,
PRIMARY KEY CLUSTERED
(
	[id_mascota] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[MENSAJES] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MENSAJES](
	[id_mensaje] [int] IDENTITY(1,1) NOT NULL,
	[id_emisor] [int] NULL,
	[id_receptor] [int] NULL,
	[mensaje] [varchar](1000) NOT NULL,
	[fecha] [datetime] NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_mensaje] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[OFERTAS_AYUDA] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OFERTAS_AYUDA](
	[id_oferta] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NULL,
	[id_categoria] [int] NULL,
	[id_ubicacion] [int] NULL,
	[titulo] [varchar](100) NOT NULL,
	[descripcion] [varchar](500) NOT NULL,
	[fecha_publicacion] [datetime] NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_oferta] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[PARTICIPANTES_ACTIVIDAD] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PARTICIPANTES_ACTIVIDAD](
	[id_participacion] [int] IDENTITY(1,1) NOT NULL,
	[id_actividad] [int] NULL,
	[id_usuario] [int] NULL,
	[fecha_registro] [datetime] NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_participacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[REPORTES_COMUNITARIOS] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[REPORTES_COMUNITARIOS](
	[id_reporte] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NULL,
	[id_categoria] [int] NULL,
	[id_ubicacion] [int] NULL,
	[descripcion] [varchar](500) NOT NULL,
	[estado] [varchar](20) NULL,
	[fecha] [datetime] NULL,
PRIMARY KEY CLUSTERED
(
	[id_reporte] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[SOLICITUDES_AYUDA] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SOLICITUDES_AYUDA](
	[id_solicitud] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NULL,
	[id_categoria] [int] NULL,
	[id_ubicacion] [int] NULL,
	[titulo] [varchar](100) NOT NULL,
	[descripcion] [varchar](500) NOT NULL,
	[fecha_publicacion] [datetime] NULL,
	[prioridad] [varchar](20) NULL,
	[estado] [varchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[id_solicitud] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[UBICACIONES] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UBICACIONES](
	[id_ubicacion] [int] IDENTITY(1,1) NOT NULL,
	[direccion] [varchar](150) NOT NULL,
	[departamento] [varchar](100) NULL,
	[latitud] [decimal](10, 7) NULL,
	[longitud] [decimal](10, 7) NULL,
PRIMARY KEY CLUSTERED
(
	[id_ubicacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[USUARIO_HABILIDADES] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[USUARIO_HABILIDADES](
	[id_usuario] [int] NOT NULL,
	[id_habilidad] [int] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_usuario] ASC,
	[id_habilidad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[USUARIOS] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[USUARIOS](
	[id_usuario] [int] IDENTITY(1,1) NOT NULL,
	[nombres] [varchar](50) NOT NULL,
	[apellidos] [varchar](50) NOT NULL,
	[correo] [varchar](100) NOT NULL,
	[contrasena] [varchar](255) NOT NULL,
	[telefono] [varchar](15) NULL,
	[departamento] [varchar](100) NULL,
	[direccion] [varchar](150) NULL,
	[biografia] [varchar](1000) NULL,
	[foto] [varchar](255) NULL,
	[rol] [varchar](20) NULL,
	[fecha_registro] [datetime] NULL,
PRIMARY KEY CLUSTERED
(
	[id_usuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED
(
	[correo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Donaciones_Usuario] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
CREATE NONCLUSTERED INDEX [IX_Donaciones_Usuario] ON [dbo].[DONACIONES]
(
	[id_usuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Mascotas_Usuario] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
CREATE NONCLUSTERED INDEX [IX_Mascotas_Usuario] ON [dbo].[MASCOTAS]
(
	[id_usuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Solicitudes_Usuario] Fecha de script: 24/11/2026 08:04:00 p. m. ******/
CREATE NONCLUSTERED INDEX [IX_Solicitudes_Usuario] ON [dbo].[SOLICITUDES_AYUDA]
(
	[id_usuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[ACTIVIDADES] ADD  DEFAULT ('Programada') FOR [estado]
GO
ALTER TABLE [dbo].[AYUDAS] ADD  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[AYUDAS] ADD  DEFAULT ('En Proceso') FOR [estado]
GO
ALTER TABLE [dbo].[CATEGORIAS] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[DONACIONES] ADD  DEFAULT (getdate()) FOR [fecha_publicacion]
GO
ALTER TABLE [dbo].[DONACIONES] ADD  DEFAULT ('Disponible') FOR [estado]
GO
ALTER TABLE [dbo].[MASCOTAS] ADD  DEFAULT ('Perdido') FOR [estado]
GO
ALTER TABLE [dbo].[MASCOTAS] ADD  DEFAULT (getdate()) FOR [fecha_reporte]
GO
ALTER TABLE [dbo].[MENSAJES] ADD  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[MENSAJES] ADD  DEFAULT ('Enviado') FOR [estado]
GO
ALTER TABLE [dbo].[OFERTAS_AYUDA] ADD  DEFAULT (getdate()) FOR [fecha_publicacion]
GO
ALTER TABLE [dbo].[OFERTAS_AYUDA] ADD  DEFAULT ('Disponible') FOR [estado]
GO
ALTER TABLE [dbo].[PARTICIPANTES_ACTIVIDAD] ADD  DEFAULT (getdate()) FOR [fecha_registro]
GO
ALTER TABLE [dbo].[PARTICIPANTES_ACTIVIDAD] ADD  DEFAULT ('Inscrito') FOR [estado]
GO
ALTER TABLE [dbo].[REPORTES_COMUNITARIOS] ADD  DEFAULT ('Pendiente') FOR [estado]
GO
ALTER TABLE [dbo].[REPORTES_COMUNITARIOS] ADD  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[SOLICITUDES_AYUDA] ADD  DEFAULT (getdate()) FOR [fecha_publicacion]
GO
ALTER TABLE [dbo].[SOLICITUDES_AYUDA] ADD  DEFAULT ('Media') FOR [prioridad]
GO
ALTER TABLE [dbo].[SOLICITUDES_AYUDA] ADD  DEFAULT ('Activa') FOR [estado]
GO
ALTER TABLE [dbo].[USUARIOS] ADD  DEFAULT ('Ciudadano') FOR [rol]
GO
ALTER TABLE [dbo].[USUARIOS] ADD  DEFAULT (getdate()) FOR [fecha_registro]
GO
ALTER TABLE [dbo].[ACTIVIDADES]  WITH CHECK ADD FOREIGN KEY([id_ubicacion])
REFERENCES [dbo].[UBICACIONES] ([id_ubicacion])
GO
ALTER TABLE [dbo].[ACTIVIDADES]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[AYUDAS]  WITH CHECK ADD FOREIGN KEY([id_oferta])
REFERENCES [dbo].[OFERTAS_AYUDA] ([id_oferta])
GO
ALTER TABLE [dbo].[AYUDAS]  WITH CHECK ADD FOREIGN KEY([id_solicitud])
REFERENCES [dbo].[SOLICITUDES_AYUDA] ([id_solicitud])
GO
ALTER TABLE [dbo].[DONACIONES]  WITH CHECK ADD FOREIGN KEY([id_categoria])
REFERENCES [dbo].[CATEGORIAS] ([id_categoria])
GO
ALTER TABLE [dbo].[DONACIONES]  WITH CHECK ADD FOREIGN KEY([id_ubicacion])
REFERENCES [dbo].[UBICACIONES] ([id_ubicacion])
GO
ALTER TABLE [dbo].[DONACIONES]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[MASCOTAS]  WITH CHECK ADD FOREIGN KEY([id_ubicacion])
REFERENCES [dbo].[UBICACIONES] ([id_ubicacion])
GO
ALTER TABLE [dbo].[MASCOTAS]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[MENSAJES]  WITH CHECK ADD FOREIGN KEY([id_emisor])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[MENSAJES]  WITH CHECK ADD FOREIGN KEY([id_receptor])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[OFERTAS_AYUDA]  WITH CHECK ADD FOREIGN KEY([id_categoria])
REFERENCES [dbo].[CATEGORIAS] ([id_categoria])
GO
ALTER TABLE [dbo].[OFERTAS_AYUDA]  WITH CHECK ADD FOREIGN KEY([id_ubicacion])
REFERENCES [dbo].[UBICACIONES] ([id_ubicacion])
GO
ALTER TABLE [dbo].[OFERTAS_AYUDA]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[PARTICIPANTES_ACTIVIDAD]  WITH CHECK ADD FOREIGN KEY([id_actividad])
REFERENCES [dbo].[ACTIVIDADES] ([id_actividad])
GO
ALTER TABLE [dbo].[PARTICIPANTES_ACTIVIDAD]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[REPORTES_COMUNITARIOS]  WITH CHECK ADD FOREIGN KEY([id_categoria])
REFERENCES [dbo].[CATEGORIAS] ([id_categoria])
GO
ALTER TABLE [dbo].[REPORTES_COMUNITARIOS]  WITH CHECK ADD FOREIGN KEY([id_ubicacion])
REFERENCES [dbo].[UBICACIONES] ([id_ubicacion])
GO
ALTER TABLE [dbo].[REPORTES_COMUNITARIOS]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[SOLICITUDES_AYUDA]  WITH CHECK ADD FOREIGN KEY([id_categoria])
REFERENCES [dbo].[CATEGORIAS] ([id_categoria])
GO
ALTER TABLE [dbo].[SOLICITUDES_AYUDA]  WITH CHECK ADD FOREIGN KEY([id_ubicacion])
REFERENCES [dbo].[UBICACIONES] ([id_ubicacion])
GO
ALTER TABLE [dbo].[SOLICITUDES_AYUDA]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
ALTER TABLE [dbo].[USUARIO_HABILIDADES]  WITH CHECK ADD FOREIGN KEY([id_habilidad])
REFERENCES [dbo].[HABILIDADES] ([id_habilidad])
GO
ALTER TABLE [dbo].[USUARIO_HABILIDADES]  WITH CHECK ADD FOREIGN KEY([id_usuario])
REFERENCES [dbo].[USUARIOS] ([id_usuario])
GO
