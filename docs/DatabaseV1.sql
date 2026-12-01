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
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [SportTypeRecords] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(60) NOT NULL,
        CONSTRAINT [PK_SportTypeRecords] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [UserRecords] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [PasswordHash] nvarchar(512) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [IsActive] bit NOT NULL,
        [EmailVerified] bit NOT NULL,
        [FailedLoginCount] int NOT NULL,
        [LockoutUntilUtc] datetimeoffset NULL,
        [PhotoPath] nvarchar(255) NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_UserRecords] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [FacilityRecords] (
        [Id] int NOT NULL IDENTITY,
        [SportTypeId] int NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(1500) NOT NULL,
        [HourlyRate] decimal(10,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_FacilityRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FacilityRecords_SportTypeRecords_SportTypeId] FOREIGN KEY ([SportTypeId]) REFERENCES [SportTypeRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [FacilityPhotoRecords] (
        [Id] int NOT NULL IDENTITY,
        [FacilityId] int NOT NULL,
        [Path] nvarchar(255) NOT NULL,
        [AltText] nvarchar(150) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_FacilityPhotoRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FacilityPhotoRecords_FacilityRecords_FacilityId] FOREIGN KEY ([FacilityId]) REFERENCES [FacilityRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [FacilitySlotRecords] (
        [Id] int NOT NULL IDENTITY,
        [FacilityId] int NOT NULL,
        [StartUtc] datetimeoffset NOT NULL,
        [EndUtc] datetimeoffset NOT NULL,
        [IsBlocked] bit NOT NULL,
        [BlockReason] nvarchar(250) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_FacilitySlotRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FacilitySlotRecords_FacilityRecords_FacilityId] FOREIGN KEY ([FacilityId]) REFERENCES [FacilityRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [BookingRecords] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [FacilitySlotId] int NOT NULL,
        [TotalAmount] decimal(10,2) NOT NULL,
        [Status] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [HoldExpiresAtUtc] datetimeoffset NULL,
        [CancelledAtUtc] datetimeoffset NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BookingRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BookingRecords_FacilitySlotRecords_FacilitySlotId] FOREIGN KEY ([FacilitySlotId]) REFERENCES [FacilitySlotRecords] ([Id]),
        CONSTRAINT [FK_BookingRecords_UserRecords_UserId] FOREIGN KEY ([UserId]) REFERENCES [UserRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [CheckInRecords] (
        [Id] int NOT NULL IDENTITY,
        [BookingId] int NOT NULL,
        [CheckedInByUserId] int NOT NULL,
        [CheckedInAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_CheckInRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CheckInRecords_BookingRecords_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [BookingRecords] ([Id]),
        CONSTRAINT [FK_CheckInRecords_UserRecords_CheckedInByUserId] FOREIGN KEY ([CheckedInByUserId]) REFERENCES [UserRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [PaymentRecords] (
        [Id] int NOT NULL IDENTITY,
        [BookingId] int NOT NULL,
        [ProviderReference] nvarchar(200) NOT NULL,
        [Amount] decimal(10,2) NOT NULL,
        [Currency] nvarchar(3) NOT NULL,
        [Status] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [PaidAtUtc] datetimeoffset NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PaymentRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaymentRecords_BookingRecords_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [BookingRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [SlotAllocationRecords] (
        [FacilitySlotId] int NOT NULL,
        [BookingId] int NOT NULL,
        CONSTRAINT [PK_SlotAllocationRecords] PRIMARY KEY ([FacilitySlotId]),
        CONSTRAINT [FK_SlotAllocationRecords_BookingRecords_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [BookingRecords] ([Id]),
        CONSTRAINT [FK_SlotAllocationRecords_FacilitySlotRecords_FacilitySlotId] FOREIGN KEY ([FacilitySlotId]) REFERENCES [FacilitySlotRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE TABLE [RefundRecords] (
        [Id] int NOT NULL IDENTITY,
        [PaymentId] int NOT NULL,
        [Amount] decimal(10,2) NOT NULL,
        [ProviderReference] nvarchar(200) NULL,
        [Status] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_RefundRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefundRecords_PaymentRecords_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [PaymentRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_BookingRecords_FacilitySlotId] ON [BookingRecords] ([FacilitySlotId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_BookingRecords_UserId] ON [BookingRecords] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CheckInRecords_BookingId] ON [CheckInRecords] ([BookingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_CheckInRecords_CheckedInByUserId] ON [CheckInRecords] ([CheckedInByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_FacilityPhotoRecords_FacilityId] ON [FacilityPhotoRecords] ([FacilityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_FacilityRecords_SportTypeId] ON [FacilityRecords] ([SportTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FacilitySlotRecords_FacilityId_StartUtc] ON [FacilitySlotRecords] ([FacilityId], [StartUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_PaymentRecords_BookingId] ON [PaymentRecords] ([BookingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PaymentRecords_ProviderReference] ON [PaymentRecords] ([ProviderReference]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE INDEX [IX_RefundRecords_PaymentId] ON [RefundRecords] ([PaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SlotAllocationRecords_BookingId] ON [SlotAllocationRecords] ([BookingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserRecords_Email] ON [UserRecords] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109104752_InitialFoundation'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261109104752_InitialFoundation', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN

    IF EXISTS (SELECT Name FROM SportTypeRecords GROUP BY Name HAVING COUNT(*) > 1)
        THROW 51000, 'Duplicate sport names. Review existing data before applying v1.', 1;
    IF EXISTS (SELECT Name FROM FacilityRecords GROUP BY Name HAVING COUNT(*) > 1)
        THROW 51000, 'Duplicate facility names. Review existing data before applying v1.', 1;
    IF EXISTS (SELECT PaymentId FROM RefundRecords GROUP BY PaymentId HAVING COUNT(*) > 1)
        THROW 51000, 'Multiple refunds for a payment. Review existing data before applying v1.', 1;
    IF EXISTS (SELECT ProviderReference FROM RefundRecords WHERE ProviderReference IS NOT NULL AND ProviderReference <> '' GROUP BY ProviderReference HAVING COUNT(*) > 1)
        THROW 51000, 'Duplicate refund references. Review existing data before applying v1.', 1;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    DROP INDEX [IX_RefundRecords_PaymentId] ON [RefundRecords];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    DROP INDEX [IX_PaymentRecords_ProviderReference] ON [PaymentRecords];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [UserRecords] ADD [SecurityVersion] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [RefundRecords] ADD [CompletedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [RefundRecords] ADD [LastError] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [RefundRecords] ADD [Reason] nvarchar(250) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [RefundRecords] ADD [RequestKey] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [RefundRecords] ADD [RowVersion] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentRecords]') AND [c].[name] = N'ProviderReference');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [PaymentRecords] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [PaymentRecords] ALTER COLUMN [ProviderReference] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [PaymentRecords] ADD [Provider] nvarchar(30) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [PaymentRecords] ADD [RequestKey] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [BookingRecords] ADD [CancellationReason] nvarchar(250) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    ALTER TABLE [BookingRecords] ADD [CheckInTokenHash] nvarchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE TABLE [AccountTokenRecords] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [TokenHash] nvarchar(64) NOT NULL,
        [Purpose] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [ExpiresAtUtc] datetimeoffset NOT NULL,
        [UsedAtUtc] datetimeoffset NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_AccountTokenRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AccountTokenRecords_UserRecords_UserId] FOREIGN KEY ([UserId]) REFERENCES [UserRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE TABLE [BookingNotificationRecords] (
        [Id] int NOT NULL IDENTITY,
        [BookingId] int NOT NULL,
        [Kind] int NOT NULL,
        [RecipientEmail] nvarchar(254) NOT NULL,
        [ScheduledAtUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [SentAtUtc] datetimeoffset NULL,
        [Attempts] int NOT NULL,
        [LeaseUntilUtc] datetimeoffset NULL,
        [LastError] nvarchar(500) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BookingNotificationRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BookingNotificationRecords_BookingRecords_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [BookingRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE TABLE [PaymentEventRecords] (
        [Id] int NOT NULL IDENTITY,
        [PaymentId] int NOT NULL,
        [Provider] nvarchar(30) NOT NULL,
        [EventReference] nvarchar(200) NOT NULL,
        [EventType] nvarchar(100) NOT NULL,
        [ReceivedAtUtc] datetimeoffset NOT NULL,
        [ProcessedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_PaymentEventRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaymentEventRecords_PaymentRecords_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [PaymentRecords] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN

    UPDATE PaymentRecords SET RequestKey = NEWID();
    UPDATE RefundRecords SET RequestKey = NEWID();
    UPDATE PaymentRecords SET Provider = 'Legacy' WHERE Provider = '';
    UPDATE PaymentRecords SET ProviderReference = NULL WHERE ProviderReference = '';
    UPDATE RefundRecords SET ProviderReference = NULL WHERE ProviderReference = '';

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SportTypeRecords_Name] ON [SportTypeRecords] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefundRecords_PaymentId] ON [RefundRecords] ([PaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_RefundRecords_ProviderReference] ON [RefundRecords] ([ProviderReference]) WHERE [ProviderReference] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefundRecords_RequestKey] ON [RefundRecords] ([RequestKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PaymentRecords_ProviderReference] ON [PaymentRecords] ([ProviderReference]) WHERE [ProviderReference] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PaymentRecords_RequestKey] ON [PaymentRecords] ([RequestKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FacilityRecords_Name] ON [FacilityRecords] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BookingRecords_CheckInTokenHash] ON [BookingRecords] ([CheckInTokenHash]) WHERE [CheckInTokenHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AccountTokenRecords_TokenHash] ON [AccountTokenRecords] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE INDEX [IX_AccountTokenRecords_UserId] ON [AccountTokenRecords] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BookingNotificationRecords_BookingId_Kind] ON [BookingNotificationRecords] ([BookingId], [Kind]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE INDEX [IX_PaymentEventRecords_PaymentId] ON [PaymentEventRecords] ([PaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PaymentEventRecords_Provider_EventReference] ON [PaymentEventRecords] ([Provider], [EventReference]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112022227_FinalizeDatabaseV1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112022227_FinalizeDatabaseV1', N'10.0.14');
END;

COMMIT;
GO

