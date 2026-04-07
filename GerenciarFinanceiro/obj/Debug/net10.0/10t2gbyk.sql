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
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260406185550_CriandoBanco', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Categorias] (
    [CategoriaId] nvarchar(450) NOT NULL,
    [Nome] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Categorias] PRIMARY KEY ([CategoriaId])
);

CREATE TABLE [Transacao] (
    [TransacaoId] nvarchar(450) NOT NULL,
    [NomeTransacao] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Transacao] PRIMARY KEY ([TransacaoId])
);

CREATE TABLE [Financas] (
    [Id] int NOT NULL IDENTITY,
    [Descricao] nvarchar(max) NOT NULL,
    [Valor] float NOT NULL,
    [DataDaOperacao] datetime2 NOT NULL,
    [DataDesOperacao] nvarchar(max) NOT NULL,
    [CategoriaId] nvarchar(450) NOT NULL,
    [TransacaoId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_Financas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Financas_Categorias_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categorias] ([CategoriaId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Financas_Transacao_TransacaoId] FOREIGN KEY ([TransacaoId]) REFERENCES [Transacao] ([TransacaoId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoriaId', N'Nome') AND [object_id] = OBJECT_ID(N'[Categorias]'))
    SET IDENTITY_INSERT [Categorias] ON;
INSERT INTO [Categorias] ([CategoriaId], [Nome])
VALUES (N'educacao', N'Educação'),
(N'mercado', N'Mercado'),
(N'salario', N'Salário'),
(N'viagem', N'Viagem');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoriaId', N'Nome') AND [object_id] = OBJECT_ID(N'[Categorias]'))
    SET IDENTITY_INSERT [Categorias] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'TransacaoId', N'NomeTransacao') AND [object_id] = OBJECT_ID(N'[Transacao]'))
    SET IDENTITY_INSERT [Transacao] ON;
INSERT INTO [Transacao] ([TransacaoId], [NomeTransacao])
VALUES (N'ganho', N'Ganho'),
(N'gasto', N'Gasto');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'TransacaoId', N'NomeTransacao') AND [object_id] = OBJECT_ID(N'[Transacao]'))
    SET IDENTITY_INSERT [Transacao] OFF;

CREATE INDEX [IX_Financas_CategoriaId] ON [Financas] ([CategoriaId]);

CREATE INDEX [IX_Financas_TransacaoId] ON [Financas] ([TransacaoId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260406192539_CriandoTabelas', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260406234400_Att', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260406235002_FixTabela', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260407013642_ATualiaza', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260407014528_Inicial', N'10.0.5');

COMMIT;
GO

