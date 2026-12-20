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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [Role] (
        [Id] uniqueidentifier NOT NULL,
        [DisplayName] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Role] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [User] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(150) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_User] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [WarehouseTemplates] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NULL,
        [RowCount] int NOT NULL,
        [ColumnCount] int NOT NULL,
        [AisleWidth] float NOT NULL,
        [CellWidth] float NOT NULL,
        [CellLength] float NOT NULL,
        [LayoutConfigJson] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_WarehouseTemplates] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [RoleClaim] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaim] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaim_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Role] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [UserClaim] (
        [Id] int NOT NULL IDENTITY,
        [UserId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaim] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaim_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [UserLogin] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserLogin] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogin_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [UserRole] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserRole] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRole_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Role] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRole_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [UserToken] (
        [UserId] uniqueidentifier NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserToken] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserToken_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [Warehouses] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseTemplateId] uniqueidentifier NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Description] nvarchar(500) NULL,
        [RowCount] int NOT NULL,
        [ColumnCount] int NOT NULL,
        [Width] float NOT NULL,
        [Length] float NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_Warehouses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Warehouses_WarehouseTemplates_WarehouseTemplateId] FOREIGN KEY ([WarehouseTemplateId]) REFERENCES [WarehouseTemplates] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [ExperimentScenarios] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Description] nvarchar(500) NULL,
        [WarehouseId] uniqueidentifier NULL,
        [WarehouseTemplateId] uniqueidentifier NULL,
        [OrderCount] int NOT NULL,
        [ItemsPerOrder] int NOT NULL,
        [Seed] int NULL,
        [ParametersJson] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_ExperimentScenarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExperimentScenarios_WarehouseTemplates_WarehouseTemplateId] FOREIGN KEY ([WarehouseTemplateId]) REFERENCES [WarehouseTemplates] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_ExperimentScenarios_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [Orders] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [OrderNumber] nvarchar(50) NOT NULL,
        [Status] int NOT NULL,
        [Priority] int NOT NULL,
        [OrderDate] datetime2 NOT NULL,
        [PickingStartedAt] datetime2 NULL,
        [PickingCompletedAt] datetime2 NULL,
        [CompletedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Orders_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [WarehouseCells] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Row] int NOT NULL,
        [Column] int NOT NULL,
        [CellType] int NOT NULL,
        [XCoordinate] float NOT NULL,
        [YCoordinate] float NOT NULL,
        [IsAccessible] bit NOT NULL,
        [AisleNumber] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_WarehouseCells] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WarehouseCells_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [ExperimentRuns] (
        [Id] uniqueidentifier NOT NULL,
        [ExperimentScenarioId] uniqueidentifier NOT NULL,
        [RunNumber] int NOT NULL,
        [ExecutedAt] datetime2 NOT NULL,
        [Status] int NOT NULL,
        [ExecutionDurationMs] float NOT NULL,
        [AlgorithmVersion] nvarchar(50) NOT NULL,
        [InputSnapshotJson] nvarchar(max) NOT NULL,
        [ErrorMessage] nvarchar(1000) NULL,
        [ExecutedByUserId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_ExperimentRuns] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExperimentRuns_ExperimentScenarios_ExperimentScenarioId] FOREIGN KEY ([ExperimentScenarioId]) REFERENCES [ExperimentScenarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [OptimizationRuns] (
        [Id] uniqueidentifier NOT NULL,
        [OrderId] uniqueidentifier NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [RunNumber] int NOT NULL,
        [ExecutedAt] datetime2 NOT NULL,
        [Status] int NOT NULL,
        [AlgorithmVersion] nvarchar(50) NOT NULL,
        [InputSnapshotJson] nvarchar(max) NOT NULL,
        [ParametersJson] nvarchar(max) NULL,
        [ErrorMessage] nvarchar(1000) NULL,
        [ExecutedByUserId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_OptimizationRuns] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OptimizationRuns_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OptimizationRuns_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [PickingLocations] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [WarehouseCellId] uniqueidentifier NOT NULL,
        [LocationCode] nvarchar(50) NOT NULL,
        [Aisle] nvarchar(20) NULL,
        [Rack] nvarchar(20) NULL,
        [Shelf] nvarchar(20) NULL,
        [Position] nvarchar(20) NULL,
        [Side] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_PickingLocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PickingLocations_WarehouseCells_WarehouseCellId] FOREIGN KEY ([WarehouseCellId]) REFERENCES [WarehouseCells] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PickingLocations_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [ExperimentResults] (
        [Id] uniqueidentifier NOT NULL,
        [ExperimentRunId] uniqueidentifier NOT NULL,
        [AlgorithmType] int NOT NULL,
        [TotalDistance] float NOT NULL,
        [ExecutionTimeMs] float NOT NULL,
        [ImprovementPercentage] float NULL,
        [VisitSequenceJson] nvarchar(max) NOT NULL,
        [RoutePathJson] nvarchar(max) NOT NULL,
        [MetricsJson] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_ExperimentResults] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExperimentResults_ExperimentRuns_ExperimentRunId] FOREIGN KEY ([ExperimentRunId]) REFERENCES [ExperimentRuns] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [OptimizationResults] (
        [Id] uniqueidentifier NOT NULL,
        [OptimizationRunId] uniqueidentifier NOT NULL,
        [AlgorithmType] int NOT NULL,
        [TotalDistance] float NOT NULL,
        [ExecutionTimeMs] float NOT NULL,
        [VisitSequenceJson] nvarchar(max) NOT NULL,
        [RoutePathJson] nvarchar(max) NOT NULL,
        [IsFeasible] bit NOT NULL,
        [IsBestResult] bit NOT NULL,
        [ImprovementOverInitialPercentage] float NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_OptimizationResults] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OptimizationResults_OptimizationRuns_OptimizationRunId] FOREIGN KEY ([OptimizationRunId]) REFERENCES [OptimizationRuns] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [Products] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [PickingLocationId] uniqueidentifier NOT NULL,
        [Sku] nvarchar(50) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Barcode] nvarchar(50) NULL,
        [Description] nvarchar(500) NULL,
        [Category] nvarchar(100) NULL,
        [Weight] float NOT NULL,
        [Volume] float NOT NULL,
        [Width] float NOT NULL,
        [Height] float NOT NULL,
        [Depth] float NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Products_PickingLocations_PickingLocationId] FOREIGN KEY ([PickingLocationId]) REFERENCES [PickingLocations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Products_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE TABLE [OrderLines] (
        [Id] uniqueidentifier NOT NULL,
        [OrderId] uniqueidentifier NOT NULL,
        [ProductId] uniqueidentifier NOT NULL,
        [PickingLocationId] uniqueidentifier NOT NULL,
        [Quantity] int NOT NULL,
        [InitialSequence] int NOT NULL,
        [IsPicked] bit NOT NULL,
        [PickedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_OrderLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrderLines_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderLines_PickingLocations_PickingLocationId] FOREIGN KEY ([PickingLocationId]) REFERENCES [PickingLocations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrderLines_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'CreatedAt', N'Description', N'DisplayName', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Role]'))
        SET IDENTITY_INSERT [Role] ON;
    EXEC(N'INSERT INTO [Role] ([Id], [ConcurrencyStamp], [CreatedAt], [Description], [DisplayName], [Name], [NormalizedName])
    VALUES (''11111111-1111-1111-1111-111111111111'', N''30000000-0000-0000-0000-000000000001'', ''2026-01-01T00:00:00.0000000Z'', N''Kullanıcıları, rolleri, yetkileri ve tüm sistem modüllerini yönetir.'', N''Sistem Yöneticisi'', N''Admin'', N''ADMIN''),
    (''22222222-2222-2222-2222-222222222222'', N''30000000-0000-0000-0000-000000000002'', ''2026-01-01T00:00:00.0000000Z'', N''Depoları, ürünleri, toplama noktalarını ve siparişleri yönetir.'', N''Depo Yöneticisi'', N''WarehouseManager'', N''WAREHOUSEMANAGER''),
    (''33333333-3333-3333-3333-333333333333'', N''30000000-0000-0000-0000-000000000003'', ''2026-01-01T00:00:00.0000000Z'', N''Rota optimizasyonlarını ve akademik deneyleri yürütür, sonuçları analiz eder.'', N''Araştırmacı'', N''Researcher'', N''RESEARCHER''),
    (''44444444-4444-4444-4444-444444444444'', N''30000000-0000-0000-0000-000000000004'', ''2026-01-01T00:00:00.0000000Z'', N''Yetkili olduğu toplama rotalarını görüntüler ve sipariş toplama işlemlerini gerçekleştirir.'', N''Toplama Personeli'', N''Picker'', N''PICKER'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'CreatedAt', N'Description', N'DisplayName', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Role]'))
        SET IDENTITY_INSERT [Role] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AccessFailedCount', N'ConcurrencyStamp', N'CreatedAt', N'Email', N'EmailConfirmed', N'FullName', N'IsActive', N'LockoutEnabled', N'LockoutEnd', N'NormalizedEmail', N'NormalizedUserName', N'PasswordHash', N'PhoneNumber', N'PhoneNumberConfirmed', N'SecurityStamp', N'TwoFactorEnabled', N'UpdatedAt', N'UserName') AND [object_id] = OBJECT_ID(N'[User]'))
        SET IDENTITY_INSERT [User] ON;
    EXEC(N'INSERT INTO [User] ([Id], [AccessFailedCount], [ConcurrencyStamp], [CreatedAt], [Email], [EmailConfirmed], [FullName], [IsActive], [LockoutEnabled], [LockoutEnd], [NormalizedEmail], [NormalizedUserName], [PasswordHash], [PhoneNumber], [PhoneNumberConfirmed], [SecurityStamp], [TwoFactorEnabled], [UpdatedAt], [UserName])
    VALUES (''aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'', 0, N''20000000-0000-0000-0000-000000000001'', ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''Sistem Yöneticisi'', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N''ADMIN'', N''AQAAAAIAAYagAAAAENig/FW4y6NnDSOuhEY7a+PWWaRJmQqr5Ny1Bu/JDHxFY8KezTrCawyKsa5Nj1P/JA=='', NULL, CAST(0 AS bit), N''10000000-0000-0000-0000-000000000001'', CAST(0 AS bit), NULL, N''admin''),
    (''bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb'', 0, N''20000000-0000-0000-0000-000000000002'', ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''Depo Yöneticisi'', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N''WAREHOUSEMANAGER'', N''AQAAAAIAAYagAAAAEFItkRWL5FclpDWvtD7ozAYbcVaFdJZ8ZwQAZF7OXvQx4zsBQABIXP8WuRJvwHaU0w=='', NULL, CAST(0 AS bit), N''10000000-0000-0000-0000-000000000002'', CAST(0 AS bit), NULL, N''warehousemanager''),
    (''cccccccc-cccc-cccc-cccc-cccccccccccc'', 0, N''20000000-0000-0000-0000-000000000003'', ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''Araştırmacı'', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N''RESEARCHER'', N''AQAAAAIAAYagAAAAEMeMlMO48hzQ5SyBx1c9ObbPCv0w+UDVMEy079qpq5TsspA9L+49EATvp0NefT0a5A=='', NULL, CAST(0 AS bit), N''10000000-0000-0000-0000-000000000003'', CAST(0 AS bit), NULL, N''researcher''),
    (''dddddddd-dddd-dddd-dddd-dddddddddddd'', 0, N''20000000-0000-0000-0000-000000000004'', ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''Depo Toplama Personeli'', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N''PICKER'', N''AQAAAAIAAYagAAAAEG2iHyaNpryhOtspkCUkS9brtvpZAiDMdEpRXPkAqwTsRzv4wCVxmR1woSmdDeUAkg=='', NULL, CAST(0 AS bit), N''10000000-0000-0000-0000-000000000004'', CAST(0 AS bit), NULL, N''picker'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AccessFailedCount', N'ConcurrencyStamp', N'CreatedAt', N'Email', N'EmailConfirmed', N'FullName', N'IsActive', N'LockoutEnabled', N'LockoutEnd', N'NormalizedEmail', N'NormalizedUserName', N'PasswordHash', N'PhoneNumber', N'PhoneNumberConfirmed', N'SecurityStamp', N'TwoFactorEnabled', N'UpdatedAt', N'UserName') AND [object_id] = OBJECT_ID(N'[User]'))
        SET IDENTITY_INSERT [User] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClaimType', N'ClaimValue', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleClaim]'))
        SET IDENTITY_INSERT [RoleClaim] ON;
    EXEC(N'INSERT INTO [RoleClaim] ([Id], [ClaimType], [ClaimValue], [RoleId])
    VALUES (1, N''permission'', N''dashboard.view'', ''11111111-1111-1111-1111-111111111111''),
    (2, N''permission'', N''warehouses.view'', ''11111111-1111-1111-1111-111111111111''),
    (3, N''permission'', N''warehouses.create'', ''11111111-1111-1111-1111-111111111111''),
    (4, N''permission'', N''warehouses.edit'', ''11111111-1111-1111-1111-111111111111''),
    (5, N''permission'', N''warehouses.delete'', ''11111111-1111-1111-1111-111111111111''),
    (6, N''permission'', N''warehouseLayouts.view'', ''11111111-1111-1111-1111-111111111111''),
    (7, N''permission'', N''warehouseLayouts.manage'', ''11111111-1111-1111-1111-111111111111''),
    (8, N''permission'', N''products.view'', ''11111111-1111-1111-1111-111111111111''),
    (9, N''permission'', N''products.create'', ''11111111-1111-1111-1111-111111111111''),
    (10, N''permission'', N''products.edit'', ''11111111-1111-1111-1111-111111111111''),
    (11, N''permission'', N''products.delete'', ''11111111-1111-1111-1111-111111111111''),
    (12, N''permission'', N''pickingLocations.view'', ''11111111-1111-1111-1111-111111111111''),
    (13, N''permission'', N''pickingLocations.manage'', ''11111111-1111-1111-1111-111111111111''),
    (14, N''permission'', N''orders.view'', ''11111111-1111-1111-1111-111111111111''),
    (15, N''permission'', N''orders.create'', ''11111111-1111-1111-1111-111111111111''),
    (16, N''permission'', N''orders.edit'', ''11111111-1111-1111-1111-111111111111''),
    (17, N''permission'', N''orders.cancel'', ''11111111-1111-1111-1111-111111111111''),
    (18, N''permission'', N''optimizations.view'', ''11111111-1111-1111-1111-111111111111''),
    (19, N''permission'', N''optimizations.execute'', ''11111111-1111-1111-1111-111111111111''),
    (20, N''permission'', N''experiments.view'', ''11111111-1111-1111-1111-111111111111''),
    (21, N''permission'', N''experiments.manage'', ''11111111-1111-1111-1111-111111111111''),
    (22, N''permission'', N''experiments.execute'', ''11111111-1111-1111-1111-111111111111''),
    (23, N''permission'', N''picking.view'', ''11111111-1111-1111-1111-111111111111''),
    (24, N''permission'', N''picking.start'', ''11111111-1111-1111-1111-111111111111''),
    (25, N''permission'', N''picking.complete'', ''11111111-1111-1111-1111-111111111111''),
    (26, N''permission'', N''users.view'', ''11111111-1111-1111-1111-111111111111''),
    (27, N''permission'', N''users.create'', ''11111111-1111-1111-1111-111111111111''),
    (28, N''permission'', N''users.edit'', ''11111111-1111-1111-1111-111111111111''),
    (29, N''permission'', N''users.deactivate'', ''11111111-1111-1111-1111-111111111111''),
    (30, N''permission'', N''roles.view'', ''11111111-1111-1111-1111-111111111111''),
    (31, N''permission'', N''roles.manage'', ''11111111-1111-1111-1111-111111111111''),
    (32, N''permission'', N''roles.permissions.manage'', ''11111111-1111-1111-1111-111111111111''),
    (33, N''permission'', N''dashboard.view'', ''22222222-2222-2222-2222-222222222222''),
    (34, N''permission'', N''warehouses.view'', ''22222222-2222-2222-2222-222222222222''),
    (35, N''permission'', N''warehouses.create'', ''22222222-2222-2222-2222-222222222222''),
    (36, N''permission'', N''warehouses.edit'', ''22222222-2222-2222-2222-222222222222''),
    (37, N''permission'', N''warehouses.delete'', ''22222222-2222-2222-2222-222222222222''),
    (38, N''permission'', N''warehouseLayouts.view'', ''22222222-2222-2222-2222-222222222222''),
    (39, N''permission'', N''warehouseLayouts.manage'', ''22222222-2222-2222-2222-222222222222''),
    (40, N''permission'', N''products.view'', ''22222222-2222-2222-2222-222222222222''),
    (41, N''permission'', N''products.create'', ''22222222-2222-2222-2222-222222222222''),
    (42, N''permission'', N''products.edit'', ''22222222-2222-2222-2222-222222222222'');
    INSERT INTO [RoleClaim] ([Id], [ClaimType], [ClaimValue], [RoleId])
    VALUES (43, N''permission'', N''products.delete'', ''22222222-2222-2222-2222-222222222222''),
    (44, N''permission'', N''pickingLocations.view'', ''22222222-2222-2222-2222-222222222222''),
    (45, N''permission'', N''pickingLocations.manage'', ''22222222-2222-2222-2222-222222222222''),
    (46, N''permission'', N''orders.view'', ''22222222-2222-2222-2222-222222222222''),
    (47, N''permission'', N''orders.create'', ''22222222-2222-2222-2222-222222222222''),
    (48, N''permission'', N''orders.edit'', ''22222222-2222-2222-2222-222222222222''),
    (49, N''permission'', N''orders.cancel'', ''22222222-2222-2222-2222-222222222222''),
    (50, N''permission'', N''optimizations.view'', ''22222222-2222-2222-2222-222222222222''),
    (51, N''permission'', N''optimizations.execute'', ''22222222-2222-2222-2222-222222222222''),
    (52, N''permission'', N''dashboard.view'', ''33333333-3333-3333-3333-333333333333''),
    (53, N''permission'', N''warehouses.view'', ''33333333-3333-3333-3333-333333333333''),
    (54, N''permission'', N''warehouseLayouts.view'', ''33333333-3333-3333-3333-333333333333''),
    (55, N''permission'', N''products.view'', ''33333333-3333-3333-3333-333333333333''),
    (56, N''permission'', N''pickingLocations.view'', ''33333333-3333-3333-3333-333333333333''),
    (57, N''permission'', N''orders.view'', ''33333333-3333-3333-3333-333333333333''),
    (58, N''permission'', N''optimizations.view'', ''33333333-3333-3333-3333-333333333333''),
    (59, N''permission'', N''optimizations.execute'', ''33333333-3333-3333-3333-333333333333''),
    (60, N''permission'', N''experiments.view'', ''33333333-3333-3333-3333-333333333333''),
    (61, N''permission'', N''experiments.manage'', ''33333333-3333-3333-3333-333333333333''),
    (62, N''permission'', N''experiments.execute'', ''33333333-3333-3333-3333-333333333333''),
    (63, N''permission'', N''dashboard.view'', ''44444444-4444-4444-4444-444444444444''),
    (64, N''permission'', N''picking.view'', ''44444444-4444-4444-4444-444444444444''),
    (65, N''permission'', N''picking.start'', ''44444444-4444-4444-4444-444444444444''),
    (66, N''permission'', N''picking.complete'', ''44444444-4444-4444-4444-444444444444'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClaimType', N'ClaimValue', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleClaim]'))
        SET IDENTITY_INSERT [RoleClaim] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRole]'))
        SET IDENTITY_INSERT [UserRole] ON;
    EXEC(N'INSERT INTO [UserRole] ([RoleId], [UserId])
    VALUES (''11111111-1111-1111-1111-111111111111'', ''aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa''),
    (''22222222-2222-2222-2222-222222222222'', ''bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb''),
    (''33333333-3333-3333-3333-333333333333'', ''cccccccc-cccc-cccc-cccc-cccccccccccc''),
    (''44444444-4444-4444-4444-444444444444'', ''dddddddd-dddd-dddd-dddd-dddddddddddd'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRole]'))
        SET IDENTITY_INSERT [UserRole] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ExperimentResults_ExperimentRunId_AlgorithmType] ON [ExperimentResults] ([ExperimentRunId], [AlgorithmType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExperimentRuns_ExecutedAt] ON [ExperimentRuns] ([ExecutedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ExperimentRuns_ExperimentScenarioId_RunNumber] ON [ExperimentRuns] ([ExperimentScenarioId], [RunNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExperimentRuns_Status] ON [ExperimentRuns] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExperimentScenarios_Name] ON [ExperimentScenarios] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExperimentScenarios_WarehouseId] ON [ExperimentScenarios] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExperimentScenarios_WarehouseTemplateId] ON [ExperimentScenarios] ([WarehouseTemplateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OptimizationResults_OptimizationRunId_AlgorithmType] ON [OptimizationResults] ([OptimizationRunId], [AlgorithmType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OptimizationRuns_ExecutedAt] ON [OptimizationRuns] ([ExecutedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OptimizationRuns_OrderId] ON [OptimizationRuns] ([OrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OptimizationRuns_Status] ON [OptimizationRuns] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OptimizationRuns_WarehouseId] ON [OptimizationRuns] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OrderLines_OrderId_InitialSequence] ON [OrderLines] ([OrderId], [InitialSequence]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderLines_OrderId_ProductId_PickingLocationId] ON [OrderLines] ([OrderId], [ProductId], [PickingLocationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderLines_PickingLocationId] ON [OrderLines] ([PickingLocationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderLines_ProductId] ON [OrderLines] ([ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_CompletedByUserId] ON [Orders] ([CompletedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Orders_OrderNumber] ON [Orders] ([OrderNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_Status] ON [Orders] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_WarehouseId] ON [Orders] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PickingLocations_WarehouseCellId] ON [PickingLocations] ([WarehouseCellId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PickingLocations_WarehouseId_LocationCode] ON [PickingLocations] ([WarehouseId], [LocationCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Products_PickingLocationId] ON [Products] ([PickingLocationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Products_WarehouseId_Sku] ON [Products] ([WarehouseId], [Sku]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Role] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaim_RoleId] ON [RoleClaim] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [User] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [User] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaim_UserId] ON [UserClaim] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogin_UserId] ON [UserLogin] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRole_RoleId] ON [UserRole] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WarehouseCells_WarehouseId_Row_Column] ON [WarehouseCells] ([WarehouseId], [Row], [Column]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Warehouses_Code] ON [Warehouses] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Warehouses_WarehouseTemplateId] ON [Warehouses] ([WarehouseTemplateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WarehouseTemplates_Code] ON [WarehouseTemplates] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118125323_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261118125323_InitialCreate', N'10.0.1');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [RoleClaim] DROP CONSTRAINT [FK_RoleClaim_Role_RoleId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserClaim] DROP CONSTRAINT [FK_UserClaim_User_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserLogin] DROP CONSTRAINT [FK_UserLogin_User_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserRole] DROP CONSTRAINT [FK_UserRole_Role_RoleId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserRole] DROP CONSTRAINT [FK_UserRole_User_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserToken] DROP CONSTRAINT [FK_UserToken_User_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserToken] DROP CONSTRAINT [PK_UserToken];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserRole] DROP CONSTRAINT [PK_UserRole];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserLogin] DROP CONSTRAINT [PK_UserLogin];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserClaim] DROP CONSTRAINT [PK_UserClaim];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [User] DROP CONSTRAINT [PK_User];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [RoleClaim] DROP CONSTRAINT [PK_RoleClaim];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [Role] DROP CONSTRAINT [PK_Role];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserToken]', N'UserTokens', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserRole]', N'UserRoles', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserLogin]', N'UserLogins', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserClaim]', N'UserClaims', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[User]', N'Users', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[RoleClaim]', N'RoleClaims', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[Role]', N'Roles', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserRoles].[IX_UserRole_RoleId]', N'IX_UserRoles_RoleId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserLogins].[IX_UserLogin_UserId]', N'IX_UserLogins_UserId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[UserClaims].[IX_UserClaim_UserId]', N'IX_UserClaims_UserId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    EXEC sp_rename N'[RoleClaims].[IX_RoleClaim_RoleId]', N'IX_RoleClaims_RoleId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserTokens] ADD CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserRoles] ADD CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserLogins] ADD CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserClaims] ADD CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [PK_Users] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [RoleClaims] ADD CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [Roles] ADD CONSTRAINT [PK_Roles] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [RoleClaims] ADD CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserClaims] ADD CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserLogins] ADD CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    ALTER TABLE [UserTokens] ADD CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123175348_RenameIdentityTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261123175348_RenameIdentityTables', N'10.0.1');
END;

COMMIT;
GO

