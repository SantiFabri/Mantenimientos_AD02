--Crear Base de datos
CREATE DATABASE Mantenimiento_AD02;
--_____________________________________--

--Crear tablas y relaciones
USE Mantenimiento_AD02;
GO
--1. TABLA: Vehiculos
CREATE TABLE Vehiculos (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Placa NVARCHAR(10) NOT NULL UNIQUE,
	Marca NVARCHAR(50) NOT NULL,
	Modelo NVARCHAR(50) NOT NULL,
	Anio SMALLINT NOT NULL,
	Kilometraje INT NOT NULL,

	CONSTRAINT CK_Vehiculos_Anio
		CHECK (Anio BETWEEN 1950 AND 2100),

	CONSTRAINT CK_Vehiculos_Kilometraje
		CHECK (Kilometraje >= 0)
);
GO

--______________________________________--

--2. Tabla tipos de mantenimiento
CREATE TABLE TipoMantenimiento (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Nombre NVARCHAR(80) NOT NULL,
	Descripcion NVARCHAR(250) NULL
);
GO

--______________________________________--

--3. Tabla de mantenimientos
CREATE TABLE Mantenimientos (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	IdVehiculo INT NOT NULL,
	IdTipoMantenimiento INT NOT NULL,
	Fecha DATE NOT NULL,
	Hora TIME(0) NOT NULL,
	Kilometraje INT NOT NULL,
	Estado NVARCHAR(30) NOT NULL DEFAULT 'PENDIENTE',
	Observaciones NVARCHAR(500) NULL,

	CONSTRAINT FK_Mantenimientos_Vehiculos
		FOREIGN KEY (IdVehiculo)
		REFERENCES Vehiculos(Id),

	CONSTRAINT FK_Mantenimientos_Tipos
		FOREIGN KEY (IdTipoMantenimiento)
		REFERENCES TipoMantenimiento(Id),

	CONSTRAINT CK_Mantenimientos_Kilometraje
		CHECK (Kilometraje >= 0)
);
GO

--______________________________________--
--4. Datos Iniciales de Vehiculos
INSERT INTO Vehiculos
	(Placa, Marca, Modelo, Anio, Kilometraje)
VALUES
	('PBA-1234', 'Chevrolet', 'Spark GT', 2020, 45000),
	('PBC-2345', 'Toyota' ,'Corolla', 2022, 28000),
	('PBD-3456', 'Kia', 'Sportage', 2021, 38000),
	('PBE-4567', 'Hyundai', 'Tucson', 2023, 18000),
	('PBF-5678', 'Nissan', 'Sentra', 2019, 65000);
GO

--______________________________________--
--5. Datos Iniciales: Tipos de Mantenimiento
INSERT INTO TipoMantenimiento
	(Nombre, Descripcion)
VALUES
	('Cambio de aceite','Cambio de aceite y revisión de filtros'),
	('Alineacion y balanceo', 'Ajustes de dirección y balanceo de ruedas'),
	('Revisión de frenos', 'Inspección de pastillas y discos de freno'),
	('Mantenimiento preventivo', 'Revisión general del vehiculo'),
	('Revisión de motor', 'Diagnóstico y revisión del motor');
GO

--______________________________________--
--6. Verificar datos
SELECT * FROM Vehiculos;
SELECT * FROM TipoMantenimiento;
SELECT * FROM Mantenimientos;
GO