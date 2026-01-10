-- Verifica se o banco existe, se não cria
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'StudentManagementDb')
BEGIN
    CREATE DATABASE StudentManagementDb;
END
GO

USE StudentManagementDb;
GO

-- Verifica e cria tabela Students se não existir
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Students')
BEGIN
    CREATE TABLE [Students] (
        [Id] uniqueidentifier NOT NULL,
        [Name] varchar(200) NOT NULL,
        [Email] varchar(150) NOT NULL,
        [Grade] varchar(50) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Students] PRIMARY KEY ([Id])
    );
    
    CREATE UNIQUE INDEX [IX_Students_Email] ON [Students] ([Email]);
END
GO

-- Verifica e cria tabela Users se não existir
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [Username] varchar(100) NOT NULL,
        [PasswordHash] varchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
    
    CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
END
GO

-- Verifica e cria tabela de migrations se não existir
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
    
    -- Insere o histórico das migrations já aplicadas
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES 
        (N'InitialCreate', N'6.0.36'),
        (N'AddUserTable', N'6.0.36');
END
GO
