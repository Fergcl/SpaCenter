-- 1. Crear la base de datos si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SPARelaxCenter')
BEGIN
    CREATE DATABASE SPARelaxCenter;
END
GO

USE SPARelaxCenter;
GO

-- 2. Tabla Clientes
CREATE TABLE Clientes (
    Id INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Clientes PRIMARY KEY (Id),
    CONSTRAINT UQ_Clientes_Email UNIQUE (Email) -- Evita correos duplicados
);
GO

-- 3. Tabla Experiencias
CREATE TABLE Experiencias (
    Id INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    Duracion INT NOT NULL, -- En minutos
    Precio DECIMAL(10, 2) NOT NULL,
    NumeroMaximoPersonas INT NOT NULL,
    CONSTRAINT PK_Experiencias PRIMARY KEY (Id),
    CONSTRAINT CK_Experiencias_Duracion CHECK (Duracion > 0), --Comprobación en la BBDD por si alguien se salta la validación en la app--
    CONSTRAINT CK_Experiencias_Precio CHECK (Precio >= 0),
    CONSTRAINT CK_Experiencias_MaxPersonas CHECK (NumeroMaximoPersonas > 0)
);
GO

-- 4. Tabla Reservas
CREATE TABLE Reservas (
    Id INT IDENTITY(1,1) NOT NULL,
    ClienteId INT NOT NULL,
    ExperienciaId INT NOT NULL,
    Fecha DATE NOT NULL,
    Hora TIME NOT NULL,
    NumeroPersonas INT NOT NULL,
    Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Reservas_Estado DEFAULT 'Pendiente',
    CONSTRAINT PK_Reservas PRIMARY KEY (Id),
    CONSTRAINT FK_Reservas_Clientes FOREIGN KEY (ClienteId) 
        REFERENCES Clientes(Id) ON DELETE NO ACTION,
    CONSTRAINT FK_Reservas_Experiencias FOREIGN KEY (ExperienciaId) 
        REFERENCES Experiencias(Id) ON DELETE NO ACTION,
    CONSTRAINT CK_Reservas_NumPersonas CHECK (NumeroPersonas > 0),
    CONSTRAINT CK_Reservas_Estado CHECK (Estado IN ('Pendiente', 'Confirmada', 'Cancelada', 'Completada'))
);
GO

-- 5. Índices en claves foráneas para mejorar el rendimiento de las consultas
CREATE INDEX IX_Reservas_ClienteId ON Reservas(ClienteId);
CREATE INDEX IX_Reservas_ExperienciaId ON Reservas(ExperienciaId);
GO

-- 6. Insertar experiencias
INSERT INTO Experiencias (Nombre, Descripcion, Duracion, Precio, NumeroMaximoPersonas)
VALUES 
    ('Circuitos de aguas', 'Recorrido hidrotermal completo con piscinas de contraste, sauna finlandesa, baño turco y duchas de sensaciones.', 90, 45.00, 12),
    ('Masajes relajantes', 'Masaje corporal completo con aceites esenciales templados para aliviar tensiones musculares y reducir el estrés.', 60, 65.00, 2),
    ('Tratamientos faciales', 'Limpieza profunda, exfoliación e hidratación intensiva adaptada a cada tipo de piel.', 50, 55.00, 1),
    ('Rituales de aromaterapia', 'Terapia sensorial que combina técnicas de masaje suave con esencias botánicas puras para equilibrar cuerpo y mente.', 75, 80.00, 2);
GO

-- 7. Insertar clientes
USE SPARelaxCenter;
GO

INSERT INTO Clientes (Nombre, Telefono, Email)
VALUES
    ('María López García',   '612345678', 'maria.lopez@email.com'),
    ('Carlos Martín Ruiz',   '623456789', 'carlos.martin@email.com'),
    ('Lucía Fernández Sanz', '634567890', 'lucia.fernandez@email.com'),
    ('Javier Gómez Torres',  '645678901', 'javier.gomez@email.com'),
    ('Ana Romero Díaz',      '656789012', 'ana.romero@email.com'),
    ('David Navarro Gil',    '667890123', 'david.navarro@email.com');
GO

-- 8. Insertar reserva
INSERT INTO Reservas (ClienteId, ExperienciaId, Fecha, Hora, NumeroPersonas)
VALUES (2, 1, '2026-12-15', '10:00', 2);
