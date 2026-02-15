CREATE DATABASE BD_T2_Puelles;
GO

USE BD_T2_Puelles;
GO

CREATE TABLE TablaPedidos
(
    id INT IDENTITY(1,1) PRIMARY KEY,
    fechaPedido DATE,
    apellidos VARCHAR(100),
    nombres VARCHAR(100),
    direccion VARCHAR(150),
    ciudadDestino VARCHAR(100)
);

INSERT INTO TablaPedidos (fechaPedido, apellidos, nombres, direccion, ciudadDestino)
VALUES 
('2024-05-10', 'Perez', 'Juan', 'Av Lima 123', 'Arequipa'),
('2025-03-15', 'Gomez', 'Maria', 'Jr Cusco 456', 'Cusco'),
('2025-07-20', 'Torres', 'Luis', 'Av Peru 789', 'Piura'),
('2023-11-02', 'Rojas', 'Ana', 'Av Brasil 321', 'Trujillo'),
('2024-01-18', 'Sanchez', 'Carla', 'Jr Tacna 55', 'Tacna'),
('2025-02-25', 'Diaz', 'Pedro', 'Av Libertad 210', 'Lima'),
('2023-06-30', 'Mendoza', 'Lucia', 'Jr Arequipa 77', 'Arequipa'),
('2024-09-12', 'Vargas', 'Fernando', 'Av Grau 88', 'Cusco'),
('2025-12-05', 'Castillo', 'Sofia', 'Jr Ayacucho 33', 'Trujillo'),
('2023-08-22', 'Ramirez', 'Carlos', 'Av Amazonas 99', 'Piura'),
('2024-04-07', 'Alvarado', 'Miguel', 'Av Independencia 101', 'Lima'),
('2025-05-19', 'Flores', 'Paola', 'Jr San Martin 202', 'Cusco'),
('2023-09-14', 'Salazar', 'Diego', 'Av Los Olivos 303', 'Arequipa'),
('2024-11-28', 'Quispe', 'Elena', 'Jr Libertad 404', 'Piura'),
('2025-08-03', 'Huaman', 'Jorge', 'Av Tacna 505', 'Trujillo');


CREATE PROCEDURE sp_ConsultaPedidosPorAnio
    @anio INT
AS
BEGIN
    SELECT id, fechaPedido, apellidos, nombres, direccion, ciudadDestino
    FROM TablaPedidos
    WHERE YEAR(fechaPedido) = @anio
END
