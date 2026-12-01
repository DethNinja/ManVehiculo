-- Ejecutar en SQL Server Management Studio o Azure Data Studio.
-- Crea la base si hace falta; no elimina ni reemplaza datos existentes.
IF DB_ID(N'vehiculodb') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE vehiculodb');
END;
GO

USE vehiculodb;
GO

IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehiculos PRIMARY KEY,
        Placa NVARCHAR(10) NOT NULL,
        Make NVARCHAR(100) NOT NULL,
        Model NVARCHAR(100) NOT NULL,
        Yr INT NOT NULL CONSTRAINT CK_Vehiculos_Yr CHECK (Yr >= 1886),
        Km INT NOT NULL CONSTRAINT CK_Vehiculos_Km CHECK (Km >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TiposMantenimiento PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(300) NULL,
        CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre)
    );
END;
GO

IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Mantenimientos PRIMARY KEY,
        IdVehiculo INT NOT NULL,
        IdTipoMantenimiento INT NOT NULL,
        Fecha DATE NOT NULL,
        Hora TIME(0) NOT NULL,
        Kilometraje INT NOT NULL CONSTRAINT CK_Mantenimientos_Kilometraje CHECK (Kilometraje >= 0),
        Estado NVARCHAR(30) NOT NULL,
        Observaciones NVARCHAR(500) NULL,
        CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculos(Id),
        CONSTRAINT FK_Mantenimientos_Tipos FOREIGN KEY (IdTipoMantenimiento) REFERENCES dbo.TiposMantenimiento(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Vehiculos_Placa' AND object_id = OBJECT_ID(N'dbo.Vehiculos'))
BEGIN
    CREATE UNIQUE INDEX UX_Vehiculos_Placa ON dbo.Vehiculos(Placa);
END;
GO

DECLARE @Vehiculos TABLE
(
    Placa NVARCHAR(10), Make NVARCHAR(100), Model NVARCHAR(100), Yr INT, Km INT
);
INSERT INTO @Vehiculos (Placa, Make, Model, Yr, Km)
VALUES
    (N'ABC-123456', N'Toyota', N'Corolla', 2020, 42000),
    (N'DEF-234567', N'Chevrolet', N'Onix', 2022, 25000),
    (N'GHI-345678', N'Kia', N'Sportage', 2019, 68000),
    (N'JKL-456789', N'Mazda', N'CX-5', 2021, 39000),
    (N'MNO-567890', N'Renault', N'Logan', 2018, 81000);

INSERT INTO dbo.Vehiculos (Placa, Make, Model, Yr, Km)
SELECT s.Placa, s.Make, s.Model, s.Yr, s.Km
FROM @Vehiculos AS s
WHERE NOT EXISTS (SELECT 1 FROM dbo.Vehiculos AS v WHERE v.Placa = s.Placa);
GO

DECLARE @Tipos TABLE (Nombre NVARCHAR(100), Descripcion NVARCHAR(300));
INSERT INTO @Tipos (Nombre, Descripcion)
VALUES
    (N'Cambio de aceite', N'Reemplazo de aceite y revisión de niveles.'),
    (N'Revisión de frenos', N'Inspección de pastillas, discos y líquido de frenos.'),
    (N'Alineación y balanceo', N'Ajuste de dirección y balanceo de ruedas.'),
    (N'Revisión general', N'Inspección preventiva de los sistemas del vehículo.'),
    (N'Cambio de filtros', N'Reemplazo de filtros de aire, aceite o combustible.');

INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
SELECT s.Nombre, s.Descripcion
FROM @Tipos AS s
WHERE NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento AS t WHERE t.Nombre = s.Nombre);
GO

-- Verificación rápida de catálogos y tablas.
SELECT COUNT(*) AS Vehiculos FROM dbo.Vehiculos;
SELECT COUNT(*) AS TiposMantenimiento FROM dbo.TiposMantenimiento;
SELECT COUNT(*) AS Mantenimientos FROM dbo.Mantenimientos;
