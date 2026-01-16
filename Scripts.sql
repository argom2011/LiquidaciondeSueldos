USE [master]
GO

/****** Object:  Database [LiquidacionesDB]    Script Date: 16/1/2026 16:17:44 ******/
CREATE DATABASE [LiquidacionesDB]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'LiquidacionesDB', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\DATA\LiquidacionesDB.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'LiquidacionesDB_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\DATA\LiquidacionesDB_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO

IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [LiquidacionesDB].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO

ALTER DATABASE [LiquidacionesDB] SET ANSI_NULL_DEFAULT OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET ANSI_NULLS OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET ANSI_PADDING OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET ANSI_WARNINGS OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET ARITHABORT OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET AUTO_CLOSE OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET AUTO_SHRINK OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET AUTO_UPDATE_STATISTICS ON 
GO

ALTER DATABASE [LiquidacionesDB] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET CURSOR_DEFAULT  GLOBAL 
GO

ALTER DATABASE [LiquidacionesDB] SET CONCAT_NULL_YIELDS_NULL OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET NUMERIC_ROUNDABORT OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET QUOTED_IDENTIFIER OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET RECURSIVE_TRIGGERS OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET  DISABLE_BROKER 
GO

ALTER DATABASE [LiquidacionesDB] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET TRUSTWORTHY OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET PARAMETERIZATION SIMPLE 
GO

ALTER DATABASE [LiquidacionesDB] SET READ_COMMITTED_SNAPSHOT OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET HONOR_BROKER_PRIORITY OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET RECOVERY SIMPLE 
GO

ALTER DATABASE [LiquidacionesDB] SET  MULTI_USER 
GO

ALTER DATABASE [LiquidacionesDB] SET PAGE_VERIFY CHECKSUM  
GO

ALTER DATABASE [LiquidacionesDB] SET DB_CHAINING OFF 
GO

ALTER DATABASE [LiquidacionesDB] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO

ALTER DATABASE [LiquidacionesDB] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO

ALTER DATABASE [LiquidacionesDB] SET DELAYED_DURABILITY = DISABLED 
GO

ALTER DATABASE [LiquidacionesDB] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO

ALTER DATABASE [LiquidacionesDB] SET QUERY_STORE = OFF
GO

ALTER DATABASE [LiquidacionesDB] SET  READ_WRITE 
GO




CREATE TABLE Empleados (
    EmpleadoId INT IDENTITY PRIMARY KEY,
    Legajo NVARCHAR(20) NOT NULL UNIQUE,
    Cuil NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    FechaNacimiento DATE,
    Email NVARCHAR(150),
    FechaAlta DATE NOT NULL,
    FechaBaja DATE NULL,
    Activo BIT NOT NULL DEFAULT 1
);


CREATE TABLE Contratos (
    ContratoId INT IDENTITY PRIMARY KEY,
    EmpleadoId INT NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NULL,
    TipoContrato NVARCHAR(50) NOT NULL,
    Categoria NVARCHAR(50),
    SueldoBasico DECIMAL(18,2) NOT NULL,
    JornadaHoras INT NOT NULL,
    CONSTRAINT FK_Contratos_Empleados FOREIGN KEY (EmpleadoId)
        REFERENCES Empleados(EmpleadoId)
);


CREATE TABLE Novedades (
    NovedadId INT IDENTITY PRIMARY KEY,
    EmpleadoId INT NOT NULL,
    Periodo CHAR(6) NOT NULL, -- AAAAMM
    Tipo NVARCHAR(50) NOT NULL,
    Cantidad DECIMAL(18,2) NOT NULL,
    Importe DECIMAL(18,2) NULL,
    Observaciones NVARCHAR(250),
    CONSTRAINT FK_Novedades_Empleados FOREIGN KEY (EmpleadoId)
        REFERENCES Empleados(EmpleadoId)
);


CREATE TABLE Liquidaciones (
    LiquidacionId INT IDENTITY PRIMARY KEY,
    EmpleadoId INT NOT NULL,
    Periodo CHAR(6) NOT NULL,
    FechaLiquidacion DATE NOT NULL,
    TotalHaberes DECIMAL(18,2) NOT NULL,
    TotalDescuentos DECIMAL(18,2) NOT NULL,
    NetoCobrar DECIMAL(18,2) NOT NULL,
    Estado NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_Liquidaciones_Empleados FOREIGN KEY (EmpleadoId)
        REFERENCES Empleados(EmpleadoId)
);


CREATE TABLE ConceptosHaberes (
    ConceptoId INT IDENTITY PRIMARY KEY,
    Codigo NVARCHAR(10) NOT NULL UNIQUE,
    Descripcion NVARCHAR(100) NOT NULL,
    Tipo CHAR(1) NOT NULL, -- H = Haber / D = Descuento
    EsRemunerativo BIT NOT NULL
);


CREATE TABLE Recibos (
    ReciboId INT IDENTITY PRIMARY KEY,
    LiquidacionId INT NOT NULL,
    ConceptoId INT NOT NULL,
    Cantidad DECIMAL(18,2),
    Importe DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Recibos_Liquidaciones FOREIGN KEY (LiquidacionId)
        REFERENCES Liquidaciones(LiquidacionId),
    CONSTRAINT FK_Recibos_Conceptos FOREIGN KEY (ConceptoId)
        REFERENCES ConceptosHaberes(ConceptoId)
);



CREATE TABLE ReglasCalculo (
    ReglaId INT IDENTITY PRIMARY KEY,
    ConceptoId INT NOT NULL,
    Formula NVARCHAR(500) NOT NULL,
    Prioridad INT NOT NULL,
    CONSTRAINT FK_Reglas_Conceptos FOREIGN KEY (ConceptoId)
        REFERENCES ConceptosHaberes(ConceptoId)
);


CREATE TABLE LiquidacionDetalle
(
    LiquidacionDetalleId INT IDENTITY(1,1) PRIMARY KEY,
    LiquidacionId       INT NOT NULL,
    ConceptoId          INT NOT NULL,
    Codigo              VARCHAR(10) NOT NULL,
    Descripcion         VARCHAR(100) NOT NULL,
    Tipo                CHAR(1) NOT NULL,      -- H / D
    Cantidad            DECIMAL(10,2) NOT NULL,
    Importe             DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_LiquidacionDetalle_Liquidaciones
        FOREIGN KEY (LiquidacionId)
        REFERENCES Liquidaciones(LiquidacionId),

    CONSTRAINT FK_LiquidacionDetalle_Conceptos
        FOREIGN KEY (ConceptoId)
        REFERENCES ConceptosHaberes(ConceptoId)
);
