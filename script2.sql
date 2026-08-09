CREATE DATABASE DBRecursosHumanos;
GO

USE DBRecursosHumanos;
GO


CREATE TABLE Departamentos
(
    cod_departamento INT IDENTITY(1,1) PRIMARY KEY,
    nombre_departamento VARCHAR(100) NOT NULL,
    fecha_registro DATETIME DEFAULT GETDATE()
);
GO


CREATE TABLE Empleados
(
    cod_empleado INT IDENTITY(1,1) PRIMARY KEY,
    nombres VARCHAR(150) NOT NULL,
    cod_departamento INT NOT NULL,
    cargo VARCHAR(100) NOT NULL,
    salario DECIMAL(12,2) NOT NULL,
    fecha_ingreso DATE NOT NULL,

    CONSTRAINT FK_Empleados_Departamentos
    FOREIGN KEY(cod_departamento)
    REFERENCES Departamentos(cod_departamento)
);
GO


INSERT INTO Departamentos(nombre_departamento)
VALUES
('Recursos Humanos'),
('Contabilidad'),
('Sistemas'),
('Logística'),
('Ventas');
GO

INSERT INTO Empleados
(nombres,cod_departamento,cargo,salario,fecha_ingreso)
VALUES
('Juan Pérez',1,'Analista RRHH',2800,'2022-03-01'),
('María López',2,'Contador',3500,'2021-05-10'),
('Carlos Ramos',3,'Desarrollador',4200,'2023-01-15'),
('Ana Torres',4,'Supervisor Logístico',3200,'2020-10-20'),
('Luis Gómez',5,'Ejecutivo de Ventas',3000,'2022-08-05');
GO


CREATE PROCEDURE sp_get_empleados
AS
BEGIN
    SELECT
        e.cod_empleado AS CodigoEmpleado,
        e.nombres AS NombresEmpleado,
        d.cod_departamento AS CodigoDepartamento,
        d.nombre_departamento AS NombreDepartamento,
        e.cargo AS Cargo,
        e.salario AS Salario,
        e.fecha_ingreso AS FechaIngreso
    FROM Empleados e
    INNER JOIN Departamentos d
        ON e.cod_departamento = d.cod_departamento
    ORDER BY e.cod_empleado;
END;
GO


CREATE PROCEDURE sp_get_departamentos
AS
BEGIN
    SELECT
        cod_departamento AS CodigoDepartamento,
        nombre_departamento AS NombreDepartamento
    FROM Departamentos;
END;
GO


CREATE PROCEDURE sp_actualizar_empleado
(
    @cod_empleado INT,
    @nombres VARCHAR(150),
    @cod_departamento INT,
    @cargo VARCHAR(100),
    @salario DECIMAL(12,2)
)
AS
BEGIN
    UPDATE Empleados
        SET nombres = @nombres,
            cod_departamento = @cod_departamento,
            cargo = @cargo,
            salario = @salario
        WHERE cod_empleado = @cod_empleado;
END;
GO