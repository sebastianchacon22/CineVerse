CREATE DATABASE CineVerseDB;
GO

USE CineVerseDB;
GO

CREATE TABLE Generos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE Peliculas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Titulo NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(MAX) NOT NULL,
    AnioEstreno INT NOT NULL,
    DuracionMinutos INT NOT NULL,
    Calificacion DECIMAL(3,1) NOT NULL,
    Director NVARCHAR(150) NOT NULL,
    ImagenUrl NVARCHAR(500) NULL,
    GeneroId INT NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Peliculas_Generos FOREIGN KEY (GeneroId) REFERENCES Generos(Id)
);
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreUsuario NVARCHAR(100) NOT NULL UNIQUE,
    ClaveHash NVARCHAR(255) NOT NULL,
    Rol NVARCHAR(50) NOT NULL
);
GO

INSERT INTO Generos (Nombre) VALUES
('Acción'),
('Drama'),
('Ciencia Ficción'),
('Comedia'),
('Terror'),
('Animación');
GO

INSERT INTO Peliculas (Titulo, Descripcion, AnioEstreno, DuracionMinutos, Calificacion, Director, ImagenUrl, GeneroId)
VALUES
('Origen', 'Un ladrón entra en los sueños para robar secretos.', 2010, 148, 8.8, 'Christopher Nolan', 'https://picsum.photos/400/600?random=1', 3),
('Interestelar', 'Un equipo viaja por el espacio para salvar a la humanidad.', 2014, 169, 8.7, 'Christopher Nolan', 'https://picsum.photos/400/600?random=2', 3),
('Gladiador', 'Un general romano busca venganza.', 2000, 155, 8.5, 'Ridley Scott', 'https://picsum.photos/400/600?random=3', 1),
('Coco', 'Un niño viaja al mundo de los muertos para descubrir la verdad sobre su familia.', 2017, 105, 8.4, 'Lee Unkrich', 'https://picsum.photos/400/600?random=4', 6),
('El Conjuro', 'Investigadores paranormales enfrentan un caso aterrador.', 2013, 112, 7.5, 'James Wan', 'https://picsum.photos/400/600?random=5', 5),
('La Terminal', 'Un hombre queda atrapado en un aeropuerto por una situación política.', 2004, 128, 7.4, 'Steven Spielberg', 'https://picsum.photos/400/600?random=6', 2);
GO