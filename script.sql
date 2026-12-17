USE [master]
GO
CREATE DATABASE [GestionPrestamos]
GO
USE [GestionPrestamos]
GO
/****** Objeto: Table [dbo].[ClienteFamiliares] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClienteFamiliares](
	[idFamiliar] [int] IDENTITY(1,1) NOT NULL,
	[idCliente] [int] NULL,
	[tipo] [nvarchar](30) NULL,
	[nombre] [nvarchar](100) NULL,
	[parentesco] [nvarchar](50) NULL,
	[telefono] [nvarchar](20) NULL,
	[direccion] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED
(
	[idFamiliar] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[ClienteGarante] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClienteGarante](
	[idClienteGarante] [int] IDENTITY(1,1) NOT NULL,
	[idCliente] [int] NULL,
	[idGarante] [int] NULL,
	[fechaAsignacion] [date] NULL,
PRIMARY KEY CLUSTERED
(
	[idClienteGarante] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[ClienteLaborales] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClienteLaborales](
	[idInformacionLaboral] [int] IDENTITY(1,1) NOT NULL,
	[idCliente] [int] NULL,
	[empresa] [nvarchar](120) NULL,
	[cargoOcupacion] [nvarchar](100) NULL,
	[tiempoLaborando] [nvarchar](50) NULL,
	[sueldo] [decimal](12, 2) NULL,
	[telefonoEmpresa] [nvarchar](20) NULL,
	[direccionEmpresa] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED
(
	[idInformacionLaboral] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[ClienteReferencias] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClienteReferencias](
	[idReferencia] [int] IDENTITY(1,1) NOT NULL,
	[idCliente] [int] NULL,
	[nombre] [nvarchar](100) NULL,
	[telefono] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[idReferencia] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Clientes] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Clientes](
	[idCliente] [int] IDENTITY(1,1) NOT NULL,
	[idTipoDocumento] [int] NOT NULL,
	[numeroDocumento] [nvarchar](30) NULL,
	[nombre] [nvarchar](80) NULL,
	[apellido] [nvarchar](80) NULL,
	[idNacionalidad] [int] NOT NULL,
	[fechaNacimiento] [date] NULL,
	[estadoCivil] [nvarchar](30) NULL,
	[correo] [nvarchar](120) NULL,
	[direccion] [nvarchar](200) NULL,
	[referenciaDireccion] [nvarchar](200) NULL,
	[limiteCredito] [decimal](12, 2) NULL,
	[estado] [nvarchar](30) NULL,
	[fechaCreacion] [datetime2](7) NULL,
	[fechaModificacion] [datetime2](7) NULL,
	[idUsuarioCreacion] [int] NULL,
	[idUsuarioModificacion] [int] NULL,
PRIMARY KEY CLUSTERED
(
	[idCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[ClienteTelefono] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClienteTelefono](
	[idTelefono] [int] IDENTITY(1,1) NOT NULL,
	[idCliente] [int] NULL,
	[tipo] [nvarchar](30) NULL,
	[numero] [nvarchar](20) NULL,
	[principal] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[idTelefono] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Nacionalidades] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Nacionalidades](
	[idNacionalidad] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](50) NULL,
	[estado] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[idNacionalidad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Prestamo] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Prestamo](
	[idPrestamo] [int] IDENTITY(1,1) NOT NULL,
	[numeroPrestamo] [nvarchar](40) NOT NULL,
	[idCliente] [int] NOT NULL,
	[idTipoPrestamo] [int] NOT NULL,
	[monto] [decimal](12, 2) NOT NULL,
	[plazo] [int] NOT NULL,
	[tasaInteres] [decimal](8, 2) NOT NULL,
	[idTipoPlazo] [int] NOT NULL,
	[idTipoAmortizacion] [int] NOT NULL,
	[incluyeSabado] [bit] NULL,
	[incluyeDomingo] [bit] NULL,
	[tipoMora] [nvarchar](20) NULL,
	[valorMora] [decimal](12, 2) NULL,
	[tipoSeguro] [nvarchar](20) NULL,
	[seguroRepartido] [bit] NOT NULL CONSTRAINT [DF_Prestamo_seguroRepartido] DEFAULT ((0)),
	[montoSeguro] [decimal](12, 2) NULL,
	[gastoCierre] [decimal](12, 2) NULL,
	[gastoCierreFinanciado] [bit] NULL,
	[desembolso] [decimal](12, 2) NULL,
	[fechaApertura] [date] NOT NULL,
	[fechaPrimerPago] [date] NOT NULL,
	[capitalPendiente] [decimal](12, 2) NULL,
	[estado] [nvarchar](30) NULL,
	[fechaCreacion] [datetime2](7) NULL,
	[fechaModificacion] [datetime2](7) NULL,
	[idUsuarioCreacion] [int] NULL,
	[idUsuarioModificacion] [int] NULL,
PRIMARY KEY CLUSTERED
(
	[idPrestamo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[PrestamosCuotas] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PrestamosCuotas](
	[idCuota] [int] IDENTITY(1,1) NOT NULL,
	[idPrestamo] [int] NOT NULL,
	[numeroCuota] [int] NOT NULL,
	[fechaPago] [date] NOT NULL,
	[capital] [decimal](12, 2) NULL,
	[interes] [decimal](12, 2) NULL,
	[seguro] [decimal](12, 2) NULL,
	[gastoCierre] [decimal](12, 2) NULL,
	[moraAcumulada] [decimal](12, 2) NULL,
	[moraPeriodos] [int] NOT NULL CONSTRAINT [DF_PrestamosCuotas_moraPeriodos] DEFAULT ((0)),
	[valorCuota] [decimal](12, 2) NOT NULL,
	[capitalPagado] [decimal](12, 2) NULL,
	[interesPagado] [decimal](12, 2) NULL,
	[seguroPagado] [decimal](12, 2) NULL,
	[moraPagada] [decimal](12, 2) NULL,
	[gastoCierrePagado] [decimal](12, 2) NOT NULL CONSTRAINT [DF_PrestamosCuotas_gastoCierrePagado] DEFAULT ((0)),
	[balance] [decimal](12, 2) NOT NULL,
	[estado] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED
(
	[idCuota] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[RecibosIngreso] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecibosIngreso](
	[idRecibo] [int] IDENTITY(1,1) NOT NULL,
	[numeroRecibo] [nvarchar](40) NOT NULL,
	[idPrestamo] [int] NOT NULL,
	[fecha] [datetime2](7) NULL,
	[tipoPago] [nvarchar](30) NOT NULL,
	[montoRecibido] [decimal](12, 2) NOT NULL,
	[totalMora] [decimal](12, 2) NULL,
	[totalInteres] [decimal](12, 2) NULL,
	[totalSeguro] [decimal](12, 2) NULL,
	[totalCapital] [decimal](12, 2) NULL,
	[totalGastoCierre] [decimal](12, 2) NOT NULL CONSTRAINT [DF_RecibosIngreso_totalGastoCierre] DEFAULT ((0)),
	[balancePosterior] [decimal](12, 2) NULL,
	[formatoImpreso] [nvarchar](10) NULL,
	[estado] [nvarchar](20) NULL,
	[idUsuario] [int] NULL,
	[fechaCreacion] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED
(
	[idRecibo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[RecibosIngresoDetalle] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecibosIngresoDetalle](
	[idDetalle] [int] IDENTITY(1,1) NOT NULL,
	[idRecibo] [int] NOT NULL,
	[idCuota] [int] NOT NULL,
	[moraAplicada] [decimal](12, 2) NULL,
	[interesAplicado] [decimal](12, 2) NULL,
	[seguroAplicado] [decimal](12, 2) NULL,
	[capitalAplicado] [decimal](12, 2) NULL,
	[gastoCierreAplicado] [decimal](12, 2) NOT NULL CONSTRAINT [DF_RecibosIngresoDetalle_gastoCierreAplicado] DEFAULT ((0)),
PRIMARY KEY CLUSTERED
(
	[idDetalle] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Renovaciones] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Renovaciones](
	[idRenovacion] [int] IDENTITY(1,1) NOT NULL,
	[idCliente] [int] NOT NULL,
	[idPrestamoNuevo] [int] NOT NULL,
	[fecha] [datetime2](7) NULL,
	[totalSaldoCancelado] [decimal](12, 2) NOT NULL,
	[desembolsoFinal] [decimal](12, 2) NOT NULL,
	[idUsuario] [int] NULL,
	[fechaCreacion] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED
(
	[idRenovacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[RenovacionesDetalle] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RenovacionesDetalle](
	[idDetalleRenovacion] [int] IDENTITY(1,1) NOT NULL,
	[idRenovacion] [int] NOT NULL,
	[idPrestamoAnterior] [int] NOT NULL,
	[baseSaldo] [nvarchar](40) NOT NULL,
	[montoCancelado] [decimal](12, 2) NOT NULL,
	[descuento] [decimal](12, 2) NULL,
	[idRecibo] [int] NULL,
PRIMARY KEY CLUSTERED
(
	[idDetalleRenovacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TiposAmortizacion] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TiposAmortizacion](
	[idTipoAmortizacion] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](40) NULL,
	[descripcion] [nvarchar](200) NULL,
	[estado] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[idTipoAmortizacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TiposDocumento] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TiposDocumento](
	[idTipoDocumento] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](50) NULL,
	[longitudMinima] [int] NULL,
	[longitudMaxima] [int] NULL,
	[mascara] [nvarchar](50) NULL,
	[estado] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[idTipoDocumento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TiposPlazo] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TiposPlazo](
	[idTipoPLAZO] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](40) NULL,
	[dias] [int] NULL,
	[estado] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[idTipoPLAZO] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TiposPrestamo] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TiposPrestamo](
	[idTipoPrestamo] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](40) NULL,
	[descripcion] [nvarchar](200) NULL,
	[estado] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[idTipoPrestamo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Usuarios] Fecha de script: 29/11/2026 20:14:31 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[idUsuario] [int] IDENTITY(1,1) NOT NULL,
	[nombres] [nvarchar](80) NOT NULL,
	[apellidos] [nvarchar](80) NOT NULL,
	[nombreUsuario] [nvarchar](50) NOT NULL,
	[contraseñaHash] [nvarchar](255) NOT NULL,
	[rol] [nvarchar](30) NOT NULL,
	[estado] [bit] NULL,
	[fechaCreacion] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED
(
	[idUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[ClienteFamiliares] ON

INSERT [dbo].[ClienteFamiliares] ([idFamiliar], [idCliente], [tipo], [nombre], [parentesco], [telefono], [direccion]) VALUES (1, 1, N'Familiar', N'Ana Gonzalez', N'Madre', N'8095550102', N'Santiago')
SET IDENTITY_INSERT [dbo].[ClienteFamiliares] OFF
GO
SET IDENTITY_INSERT [dbo].[ClienteGarante] ON

INSERT [dbo].[ClienteGarante] ([idClienteGarante], [idCliente], [idGarante], [fechaAsignacion]) VALUES (1, 1, 2, CAST(N'2026-11-28' AS Date))
SET IDENTITY_INSERT [dbo].[ClienteGarante] OFF
GO
SET IDENTITY_INSERT [dbo].[ClienteLaborales] ON

INSERT [dbo].[ClienteLaborales] ([idInformacionLaboral], [idCliente], [empresa], [cargoOcupacion], [tiempoLaborando], [sueldo], [telefonoEmpresa], [direccionEmpresa]) VALUES (1, 1, N'Empresa de Prueba', N'Administradora', N'3 anos', CAST(35000.00 AS Decimal(12, 2)), N'8095550103', N'Santiago')
SET IDENTITY_INSERT [dbo].[ClienteLaborales] OFF
GO
SET IDENTITY_INSERT [dbo].[ClienteReferencias] ON

INSERT [dbo].[ClienteReferencias] ([idReferencia], [idCliente], [nombre], [telefono]) VALUES (1, 1, N'Laura Perez', N'8095550104')
SET IDENTITY_INSERT [dbo].[ClienteReferencias] OFF
GO
SET IDENTITY_INSERT [dbo].[Clientes] ON

INSERT [dbo].[Clientes] ([idCliente], [idTipoDocumento], [numeroDocumento], [nombre], [apellido], [idNacionalidad], [fechaNacimiento], [estadoCivil], [correo], [direccion], [referenciaDireccion], [limiteCredito], [estado], [fechaCreacion], [fechaModificacion], [idUsuarioCreacion], [idUsuarioModificacion]) VALUES (1, 1, N'00100000002', N'Maria', N'Gonzalez', 1, CAST(N'1998-03-15' AS Date), N'Soltera', N'maria.prueba@email.com', N'Los Jardines, Santiago', N'Frente a la escuela', CAST(100000.00 AS Decimal(12, 2)), N'Activo', CAST(N'2026-11-28T17:38:19.8062134' AS DateTime2), NULL, 1, 1)
INSERT [dbo].[Clientes] ([idCliente], [idTipoDocumento], [numeroDocumento], [nombre], [apellido], [idNacionalidad], [fechaNacimiento], [estadoCivil], [correo], [direccion], [referenciaDireccion], [limiteCredito], [estado], [fechaCreacion], [fechaModificacion], [idUsuarioCreacion], [idUsuarioModificacion]) VALUES (2, 1, N'00100000003', N'Pedro', N'Martinez', 1, CAST(N'1990-08-20' AS Date), N'Casado', N'pedro.prueba@email.com', N'Punal, Santiago', N'Cerca del mercado', CAST(80000.00 AS Decimal(12, 2)), N'Activo', CAST(N'2026-11-28T17:38:19.8072825' AS DateTime2), NULL, 1, 1)
SET IDENTITY_INSERT [dbo].[Clientes] OFF
GO
SET IDENTITY_INSERT [dbo].[ClienteTelefono] ON

INSERT [dbo].[ClienteTelefono] ([idTelefono], [idCliente], [tipo], [numero], [principal]) VALUES (1, 1, N'Celular', N'8095550101', 1)
SET IDENTITY_INSERT [dbo].[ClienteTelefono] OFF
GO
SET IDENTITY_INSERT [dbo].[Nacionalidades] ON

INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (1, N'Dominicana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (2, N'Haitiana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (3, N'Venezolana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (4, N'Colombiana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (5, N'Estadounidense', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (6, N'Dominicana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (7, N'Haitiana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (8, N'Venezolana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (9, N'Colombiana', 1)
INSERT [dbo].[Nacionalidades] ([idNacionalidad], [nombre], [estado]) VALUES (10, N'Estadounidense', 1)
SET IDENTITY_INSERT [dbo].[Nacionalidades] OFF
GO
SET IDENTITY_INSERT [dbo].[Prestamo] ON

INSERT [dbo].[Prestamo] ([idPrestamo], [numeroPrestamo], [idCliente], [idTipoPrestamo], [monto], [plazo], [tasaInteres], [idTipoPlazo], [idTipoAmortizacion], [incluyeSabado], [incluyeDomingo], [tipoMora], [valorMora], [tipoSeguro], [montoSeguro], [gastoCierre], [gastoCierreFinanciado], [desembolso], [fechaApertura], [fechaPrimerPago], [capitalPendiente], [estado], [fechaCreacion], [fechaModificacion], [idUsuarioCreacion], [idUsuarioModificacion]) VALUES (1, N'PRE-PRUEBA-001', 1, 1, CAST(10000.00 AS Decimal(12, 2)), 4, CAST(10.00 AS Decimal(8, 2)), 3, 2, 0, 0, N'Fijo', CAST(100.00 AS Decimal(12, 2)), N'Ninguno', CAST(0.00 AS Decimal(12, 2)), CAST(200.00 AS Decimal(12, 2)), 0, CAST(9800.00 AS Decimal(12, 2)), CAST(N'2026-11-28' AS Date), CAST(N'2026-12-05' AS Date), CAST(10000.00 AS Decimal(12, 2)), N'Activo', CAST(N'2026-11-28T17:38:19.8112653' AS DateTime2), NULL, 1, 1)
INSERT [dbo].[Prestamo] ([idPrestamo], [numeroPrestamo], [idCliente], [idTipoPrestamo], [monto], [plazo], [tasaInteres], [idTipoPlazo], [idTipoAmortizacion], [incluyeSabado], [incluyeDomingo], [tipoMora], [valorMora], [tipoSeguro], [montoSeguro], [gastoCierre], [gastoCierreFinanciado], [desembolso], [fechaApertura], [fechaPrimerPago], [capitalPendiente], [estado], [fechaCreacion], [fechaModificacion], [idUsuarioCreacion], [idUsuarioModificacion]) VALUES (2, N'PRE-PRUEBA-002', 1, 1, CAST(15000.00 AS Decimal(12, 2)), 4, CAST(10.00 AS Decimal(8, 2)), 3, 2, 0, 0, N'Fijo', CAST(100.00 AS Decimal(12, 2)), N'Ninguno', CAST(0.00 AS Decimal(12, 2)), CAST(200.00 AS Decimal(12, 2)), 0, CAST(14800.00 AS Decimal(12, 2)), CAST(N'2026-11-28' AS Date), CAST(N'2026-12-05' AS Date), CAST(15000.00 AS Decimal(12, 2)), N'Activo', CAST(N'2026-11-28T17:38:19.8132309' AS DateTime2), NULL, 1, 1)
SET IDENTITY_INSERT [dbo].[Prestamo] OFF
GO
SET IDENTITY_INSERT [dbo].[PrestamosCuotas] ON

INSERT [dbo].[PrestamosCuotas] ([idCuota], [idPrestamo], [numeroCuota], [fechaPago], [capital], [interes], [seguro], [gastoCierre], [moraAcumulada], [valorCuota], [capitalPagado], [interesPagado], [seguroPagado], [moraPagada], [balance], [estado]) VALUES (1, 1, 1, CAST(N'2026-12-05' AS Date), CAST(2500.00 AS Decimal(12, 2)), CAST(250.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(2750.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(2750.00 AS Decimal(12, 2)), N'Pendiente')
SET IDENTITY_INSERT [dbo].[PrestamosCuotas] OFF
GO
SET IDENTITY_INSERT [dbo].[RecibosIngreso] ON

INSERT [dbo].[RecibosIngreso] ([idRecibo], [numeroRecibo], [idPrestamo], [fecha], [tipoPago], [montoRecibido], [totalMora], [totalInteres], [totalSeguro], [totalCapital], [balancePosterior], [formatoImpreso], [estado], [idUsuario], [fechaCreacion]) VALUES (1, N'REC-PRUEBA-001', 1, CAST(N'2026-11-28T17:38:19.8163867' AS DateTime2), N'Efectivo', CAST(1000.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(100.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(900.00 AS Decimal(12, 2)), CAST(9000.00 AS Decimal(12, 2)), N'80mm', N'Activo', 1, CAST(N'2026-11-28T17:38:19.8163867' AS DateTime2))
SET IDENTITY_INSERT [dbo].[RecibosIngreso] OFF
GO
SET IDENTITY_INSERT [dbo].[RecibosIngresoDetalle] ON

INSERT [dbo].[RecibosIngresoDetalle] ([idDetalle], [idRecibo], [idCuota], [moraAplicada], [interesAplicado], [seguroAplicado], [capitalAplicado]) VALUES (1, 1, 1, CAST(0.00 AS Decimal(12, 2)), CAST(100.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), CAST(900.00 AS Decimal(12, 2)))
SET IDENTITY_INSERT [dbo].[RecibosIngresoDetalle] OFF
GO
SET IDENTITY_INSERT [dbo].[Renovaciones] ON

INSERT [dbo].[Renovaciones] ([idRenovacion], [idCliente], [idPrestamoNuevo], [fecha], [totalSaldoCancelado], [desembolsoFinal], [idUsuario], [fechaCreacion]) VALUES (1, 1, 2, CAST(N'2026-11-28T17:38:19.8178058' AS DateTime2), CAST(9000.00 AS Decimal(12, 2)), CAST(6000.00 AS Decimal(12, 2)), 1, CAST(N'2026-11-28T17:38:19.8178058' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Renovaciones] OFF
GO
SET IDENTITY_INSERT [dbo].[RenovacionesDetalle] ON

INSERT [dbo].[RenovacionesDetalle] ([idDetalleRenovacion], [idRenovacion], [idPrestamoAnterior], [baseSaldo], [montoCancelado], [descuento], [idRecibo]) VALUES (1, 1, 1, N'Capital pendiente', CAST(9000.00 AS Decimal(12, 2)), CAST(0.00 AS Decimal(12, 2)), 1)
SET IDENTITY_INSERT [dbo].[RenovacionesDetalle] OFF
GO
SET IDENTITY_INSERT [dbo].[TiposAmortizacion] ON

INSERT [dbo].[TiposAmortizacion] ([idTipoAmortizacion], [nombre], [descripcion], [estado]) VALUES (1, N'Saldo absoluto', N'Cálculo sobre el monto inicial', 1)
INSERT [dbo].[TiposAmortizacion] ([idTipoAmortizacion], [nombre], [descripcion], [estado]) VALUES (2, N'Saldo insoluto', N'Cálculo sobre el capital pendiente', 1)
INSERT [dbo].[TiposAmortizacion] ([idTipoAmortizacion], [nombre], [descripcion], [estado]) VALUES (3, N'Saldo fijo', N'Cuotas con importe fijo', 1)
SET IDENTITY_INSERT [dbo].[TiposAmortizacion] OFF
GO
SET IDENTITY_INSERT [dbo].[TiposDocumento] ON

INSERT [dbo].[TiposDocumento] ([idTipoDocumento], [nombre], [longitudMinima], [longitudMaxima], [mascara], [estado]) VALUES (1, N'Cédula', 11, 11, N'000-0000000-0', 1)
INSERT [dbo].[TiposDocumento] ([idTipoDocumento], [nombre], [longitudMinima], [longitudMaxima], [mascara], [estado]) VALUES (2, N'Pasaporte', 6, 20, NULL, 1)
INSERT [dbo].[TiposDocumento] ([idTipoDocumento], [nombre], [longitudMinima], [longitudMaxima], [mascara], [estado]) VALUES (3, N'RNC', 9, 9, N'000000000', 1)
SET IDENTITY_INSERT [dbo].[TiposDocumento] OFF
GO
SET IDENTITY_INSERT [dbo].[TiposPlazo] ON

INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (1, N'Diario', 1, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (2, N'Cada 2 días', 2, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (3, N'Semanal', 7, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (4, N'Cada 14 días', 14, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (5, N'Quincenal', 15, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (6, N'Mensual', 30, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (7, N'Trimestral', 90, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (8, N'Semestral', 180, 1)
INSERT [dbo].[TiposPlazo] ([idTipoPLAZO], [nombre], [dias], [estado]) VALUES (9, N'Anual', 365, 1)
SET IDENTITY_INSERT [dbo].[TiposPlazo] OFF
GO
SET IDENTITY_INSERT [dbo].[TiposPrestamo] ON

INSERT [dbo].[TiposPrestamo] ([idTipoPrestamo], [nombre], [descripcion], [estado]) VALUES (1, N'Personal', N'Préstamo personal', 1)
INSERT [dbo].[TiposPrestamo] ([idTipoPrestamo], [nombre], [descripcion], [estado]) VALUES (2, N'Comercial', N'Préstamo para actividades comerciales', 1)
INSERT [dbo].[TiposPrestamo] ([idTipoPrestamo], [nombre], [descripcion], [estado]) VALUES (3, N'Consumo', N'Préstamo para gastos de consumo', 1)
SET IDENTITY_INSERT [dbo].[TiposPrestamo] OFF
GO
SET IDENTITY_INSERT [dbo].[Usuarios] ON

INSERT [dbo].[Usuarios] ([idUsuario], [nombres], [apellidos], [nombreUsuario], [contraseñaHash], [rol], [estado], [fechaCreacion]) VALUES (1, N'Usuario', N'Prueba', N'usuario.prueba', N'HASH_DE_PRUEBA_NO_USAR', N'Administrador', 1, CAST(N'2026-11-28T17:38:19.8014280' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Usuarios] OFF
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Clientes__4CC511E4CB5A3913] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[Clientes] ADD UNIQUE NONCLUSTERED
(
	[numeroDocumento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Prestamo__7E6A70ADC220E3DB] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[Prestamo] ADD UNIQUE NONCLUSTERED
(
	[numeroPrestamo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [UQ_PrestamosCuotas_Numero] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[PrestamosCuotas] ADD  CONSTRAINT [UQ_PrestamosCuotas_Numero] UNIQUE NONCLUSTERED
(
	[idPrestamo] ASC,
	[numeroCuota] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__RecibosI__8C5CFD28BA940713] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[RecibosIngreso] ADD UNIQUE NONCLUSTERED
(
	[numeroRecibo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__TiposAmo__72AFBCC6AA37D571] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[TiposAmortizacion] ADD UNIQUE NONCLUSTERED
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__TiposPLA__72AFBCC635EB5777] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[TiposPlazo] ADD UNIQUE NONCLUSTERED
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__TiposPre__72AFBCC63170A2DD] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[TiposPrestamo] ADD UNIQUE NONCLUSTERED
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Usuarios__A0436BD78C9C3436] Fecha de script: 29/11/2026 20:14:31 ******/
ALTER TABLE [dbo].[Usuarios] ADD UNIQUE NONCLUSTERED
(
	[nombreUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Clientes] ADD  DEFAULT ('Activo') FOR [estado]
GO
ALTER TABLE [dbo].[Clientes] ADD  DEFAULT (sysdatetime()) FOR [fechaCreacion]
GO
ALTER TABLE [dbo].[ClienteTelefono] ADD  DEFAULT ((0)) FOR [principal]
GO
ALTER TABLE [dbo].[Nacionalidades] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[Prestamo] ADD  DEFAULT ((0)) FOR [incluyeSabado]
GO
ALTER TABLE [dbo].[Prestamo] ADD  DEFAULT ((0)) FOR [incluyeDomingo]
GO
ALTER TABLE [dbo].[Prestamo] ADD  DEFAULT ((0)) FOR [gastoCierreFinanciado]
GO
ALTER TABLE [dbo].[Prestamo] ADD  DEFAULT ('Activo') FOR [estado]
GO
ALTER TABLE [dbo].[Prestamo] ADD  DEFAULT (sysdatetime()) FOR [fechaCreacion]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [capital]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [interes]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [seguro]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [gastoCierre]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [moraAcumulada]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [capitalPagado]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [interesPagado]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [seguroPagado]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ((0)) FOR [moraPagada]
GO
ALTER TABLE [dbo].[PrestamosCuotas] ADD  DEFAULT ('Pendiente') FOR [estado]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT (sysdatetime()) FOR [fecha]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT ((0)) FOR [totalMora]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT ((0)) FOR [totalInteres]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT ((0)) FOR [totalSeguro]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT ((0)) FOR [totalCapital]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT ('Activo') FOR [estado]
GO
ALTER TABLE [dbo].[RecibosIngreso] ADD  DEFAULT (sysdatetime()) FOR [fechaCreacion]
GO
ALTER TABLE [dbo].[RecibosIngresoDetalle] ADD  DEFAULT ((0)) FOR [moraAplicada]
GO
ALTER TABLE [dbo].[RecibosIngresoDetalle] ADD  DEFAULT ((0)) FOR [interesAplicado]
GO
ALTER TABLE [dbo].[RecibosIngresoDetalle] ADD  DEFAULT ((0)) FOR [seguroAplicado]
GO
ALTER TABLE [dbo].[RecibosIngresoDetalle] ADD  DEFAULT ((0)) FOR [capitalAplicado]
GO
ALTER TABLE [dbo].[Renovaciones] ADD  DEFAULT (sysdatetime()) FOR [fecha]
GO
ALTER TABLE [dbo].[Renovaciones] ADD  DEFAULT (sysdatetime()) FOR [fechaCreacion]
GO
ALTER TABLE [dbo].[RenovacionesDetalle] ADD  DEFAULT ((0)) FOR [descuento]
GO
ALTER TABLE [dbo].[TiposAmortizacion] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[TiposDocumento] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[TiposPlazo] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[TiposPrestamo] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[Usuarios] ADD  DEFAULT ((1)) FOR [estado]
GO
ALTER TABLE [dbo].[Usuarios] ADD  DEFAULT (sysdatetime()) FOR [fechaCreacion]
GO
ALTER TABLE [dbo].[ClienteFamiliares]  WITH CHECK ADD  CONSTRAINT [FK_ClienteFamiliares_Clientes] FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[ClienteFamiliares] CHECK CONSTRAINT [FK_ClienteFamiliares_Clientes]
GO
ALTER TABLE [dbo].[ClienteGarante]  WITH CHECK ADD  CONSTRAINT [FK_ClienteGarante_Cliente] FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[ClienteGarante] CHECK CONSTRAINT [FK_ClienteGarante_Cliente]
GO
ALTER TABLE [dbo].[ClienteGarante]  WITH CHECK ADD  CONSTRAINT [FK_ClienteGarante_Garante] FOREIGN KEY([idGarante])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[ClienteGarante] CHECK CONSTRAINT [FK_ClienteGarante_Garante]
GO
ALTER TABLE [dbo].[ClienteLaborales]  WITH CHECK ADD  CONSTRAINT [FK_ClienteLaborales_Clientes] FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[ClienteLaborales] CHECK CONSTRAINT [FK_ClienteLaborales_Clientes]
GO
ALTER TABLE [dbo].[ClienteReferencias]  WITH CHECK ADD  CONSTRAINT [FK_ClienteReferencias_Clientes] FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[ClienteReferencias] CHECK CONSTRAINT [FK_ClienteReferencias_Clientes]
GO
ALTER TABLE [dbo].[Clientes]  WITH CHECK ADD FOREIGN KEY([idNacionalidad])
REFERENCES [dbo].[Nacionalidades] ([idNacionalidad])
GO
ALTER TABLE [dbo].[Clientes]  WITH CHECK ADD FOREIGN KEY([idTipoDocumento])
REFERENCES [dbo].[TiposDocumento] ([idTipoDocumento])
GO
ALTER TABLE [dbo].[Clientes]  WITH CHECK ADD  CONSTRAINT [FK_Clientes_UsuarioCreacion] FOREIGN KEY([idUsuarioCreacion])
REFERENCES [dbo].[Usuarios] ([idUsuario])
GO
ALTER TABLE [dbo].[Clientes] CHECK CONSTRAINT [FK_Clientes_UsuarioCreacion]
GO
ALTER TABLE [dbo].[Clientes]  WITH CHECK ADD  CONSTRAINT [FK_Clientes_UsuarioModificacion] FOREIGN KEY([idUsuarioModificacion])
REFERENCES [dbo].[Usuarios] ([idUsuario])
GO
ALTER TABLE [dbo].[Clientes] CHECK CONSTRAINT [FK_Clientes_UsuarioModificacion]
GO
ALTER TABLE [dbo].[ClienteTelefono]  WITH CHECK ADD  CONSTRAINT [FK_ClienteTelefono_Clientes] FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[ClienteTelefono] CHECK CONSTRAINT [FK_ClienteTelefono_Clientes]
GO
ALTER TABLE [dbo].[Prestamo]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[Prestamo]  WITH CHECK ADD FOREIGN KEY([idTipoPrestamo])
REFERENCES [dbo].[TiposPrestamo] ([idTipoPrestamo])
GO
ALTER TABLE [dbo].[Prestamo]  WITH CHECK ADD FOREIGN KEY([idTipoPlazo])
REFERENCES [dbo].[TiposPlazo] ([idTipoPLAZO])
GO
ALTER TABLE [dbo].[Prestamo]  WITH CHECK ADD FOREIGN KEY([idTipoAmortizacion])
REFERENCES [dbo].[TiposAmortizacion] ([idTipoAmortizacion])
GO
ALTER TABLE [dbo].[Prestamo]  WITH CHECK ADD  CONSTRAINT [FK_Prestamo_UsuarioCreacion] FOREIGN KEY([idUsuarioCreacion])
REFERENCES [dbo].[Usuarios] ([idUsuario])
GO
ALTER TABLE [dbo].[Prestamo] CHECK CONSTRAINT [FK_Prestamo_UsuarioCreacion]
GO
ALTER TABLE [dbo].[Prestamo]  WITH CHECK ADD  CONSTRAINT [FK_Prestamo_UsuarioModificacion] FOREIGN KEY([idUsuarioModificacion])
REFERENCES [dbo].[Usuarios] ([idUsuario])
GO
ALTER TABLE [dbo].[Prestamo] CHECK CONSTRAINT [FK_Prestamo_UsuarioModificacion]
GO
ALTER TABLE [dbo].[PrestamosCuotas]  WITH CHECK ADD FOREIGN KEY([idPrestamo])
REFERENCES [dbo].[Prestamo] ([idPrestamo])
GO
ALTER TABLE [dbo].[RecibosIngreso]  WITH CHECK ADD FOREIGN KEY([idPrestamo])
REFERENCES [dbo].[Prestamo] ([idPrestamo])
GO
ALTER TABLE [dbo].[RecibosIngresoDetalle]  WITH CHECK ADD FOREIGN KEY([idCuota])
REFERENCES [dbo].[PrestamosCuotas] ([idCuota])
GO
ALTER TABLE [dbo].[RecibosIngresoDetalle]  WITH CHECK ADD FOREIGN KEY([idRecibo])
REFERENCES [dbo].[RecibosIngreso] ([idRecibo])
GO
ALTER TABLE [dbo].[Renovaciones]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[Clientes] ([idCliente])
GO
ALTER TABLE [dbo].[Renovaciones]  WITH CHECK ADD FOREIGN KEY([idPrestamoNuevo])
REFERENCES [dbo].[Prestamo] ([idPrestamo])
GO
ALTER TABLE [dbo].[RenovacionesDetalle]  WITH CHECK ADD FOREIGN KEY([idPrestamoAnterior])
REFERENCES [dbo].[Prestamo] ([idPrestamo])
GO
ALTER TABLE [dbo].[RenovacionesDetalle]  WITH CHECK ADD FOREIGN KEY([idRecibo])
REFERENCES [dbo].[RecibosIngreso] ([idRecibo])
GO
ALTER TABLE [dbo].[RenovacionesDetalle]  WITH CHECK ADD FOREIGN KEY([idRenovacion])
REFERENCES [dbo].[Renovaciones] ([idRenovacion])
GO
ALTER TABLE [dbo].[ClienteGarante]  WITH CHECK ADD  CONSTRAINT [CK_ClienteGarante_Diferente] CHECK  (([idCliente]<>[idGarante]))
GO
ALTER TABLE [dbo].[ClienteGarante] CHECK CONSTRAINT [CK_ClienteGarante_Diferente]
GO
USE [master]
GO
ALTER DATABASE [GestionPrestamos] SET  READ_WRITE
GO
