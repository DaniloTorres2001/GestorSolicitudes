IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Solicitudes] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(20) NOT NULL,
    [Titulo] nvarchar(120) NOT NULL,
    [Descripcion] nvarchar(max) NOT NULL,
    [Area] nvarchar(max) NOT NULL,
    [Prioridad] nvarchar(max) NOT NULL,
    [Estado] nvarchar(max) NOT NULL,
    [Responsable] nvarchar(80) NULL,
    [FechaCreacion] datetime2 NOT NULL,
    [FechaVencimiento] datetime2 NULL,
    [FechaCierre] datetime2 NULL,
    CONSTRAINT [PK_Solicitudes] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Usuarios] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Rol] int NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [SolicitudesHistorial] (
    [Id] int NOT NULL IDENTITY,
    [SolicitudId] int NOT NULL,
    [EstadoAnterior] nvarchar(max) NOT NULL,
    [EstadoNuevo] nvarchar(max) NOT NULL,
    [Usuario] nvarchar(50) NOT NULL,
    [FechaCambio] datetime2 NOT NULL,
    [Comentario] nvarchar(250) NULL,
    CONSTRAINT [PK_SolicitudesHistorial] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SolicitudesHistorial_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Solicitudes_Codigo] ON [Solicitudes] ([Codigo]);
GO

CREATE INDEX [IX_SolicitudesHistorial_SolicitudId] ON [SolicitudesHistorial] ([SolicitudId]);
GO

CREATE UNIQUE INDEX [IX_Usuarios_Username] ON [Usuarios] ([Username]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260517192018_InitialCreate', N'8.0.10');
GO

COMMIT;
GO

