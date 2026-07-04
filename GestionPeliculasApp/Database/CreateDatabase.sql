-- Script SQL para crear la tabla Peliculas en SQL Server (opcional)
-- Si usas EF Core, es preferible ejecutar las migraciones con 'dotnet ef' en lugar de ejecutar este script manualmente.

CREATE DATABASE GestionPeliculasDb;
GO
USE GestionPeliculasDb;
GO

CREATE TABLE Peliculas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(100) NOT NULL,
    Anio INT NOT NULL,
    Genero NVARCHAR(50) NOT NULL,
    Recaudacion DECIMAL(18,2) NOT NULL,
    Director NVARCHAR(200) NOT NULL,
    DuracionMinutos INT NULL,
    Sinopsis NVARCHAR(MAX) NULL,
    FechaEstreno DATETIME2 NULL,
    Estado INT NOT NULL,
    ImagenUrl NVARCHAR(500) NULL
);
GO
