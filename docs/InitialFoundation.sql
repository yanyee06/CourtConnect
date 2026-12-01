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
CREATE TABLE [SportTypeRecords] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(60) NOT NULL,
    CONSTRAINT [PK_SportTypeRecords] PRIMARY KEY ([Id])
);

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

CREATE TABLE [FacilityPhotoRecords] (
    [Id] int NOT NULL IDENTITY,
    [FacilityId] int NOT NULL,
    [Path] nvarchar(255) NOT NULL,
    [AltText] nvarchar(150) NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_FacilityPhotoRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FacilityPhotoRecords_FacilityRecords_FacilityId] FOREIGN KEY ([FacilityId]) REFERENCES [FacilityRecords] ([Id])
);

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

CREATE TABLE [CheckInRecords] (
    [Id] int NOT NULL IDENTITY,
    [BookingId] int NOT NULL,
    [CheckedInByUserId] int NOT NULL,
    [CheckedInAtUtc] datetimeoffset NOT NULL,
    CONSTRAINT [PK_CheckInRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CheckInRecords_BookingRecords_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [BookingRecords] ([Id]),
    CONSTRAINT [FK_CheckInRecords_UserRecords_CheckedInByUserId] FOREIGN KEY ([CheckedInByUserId]) REFERENCES [UserRecords] ([Id])
);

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

CREATE TABLE [SlotAllocationRecords] (
    [FacilitySlotId] int NOT NULL,
    [BookingId] int NOT NULL,
    CONSTRAINT [PK_SlotAllocationRecords] PRIMARY KEY ([FacilitySlotId]),
    CONSTRAINT [FK_SlotAllocationRecords_BookingRecords_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [BookingRecords] ([Id]),
    CONSTRAINT [FK_SlotAllocationRecords_FacilitySlotRecords_FacilitySlotId] FOREIGN KEY ([FacilitySlotId]) REFERENCES [FacilitySlotRecords] ([Id])
);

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

CREATE INDEX [IX_BookingRecords_FacilitySlotId] ON [BookingRecords] ([FacilitySlotId]);

CREATE INDEX [IX_BookingRecords_UserId] ON [BookingRecords] ([UserId]);

CREATE UNIQUE INDEX [IX_CheckInRecords_BookingId] ON [CheckInRecords] ([BookingId]);

CREATE INDEX [IX_CheckInRecords_CheckedInByUserId] ON [CheckInRecords] ([CheckedInByUserId]);

CREATE INDEX [IX_FacilityPhotoRecords_FacilityId] ON [FacilityPhotoRecords] ([FacilityId]);

CREATE INDEX [IX_FacilityRecords_SportTypeId] ON [FacilityRecords] ([SportTypeId]);

CREATE UNIQUE INDEX [IX_FacilitySlotRecords_FacilityId_StartUtc] ON [FacilitySlotRecords] ([FacilityId], [StartUtc]);

CREATE INDEX [IX_PaymentRecords_BookingId] ON [PaymentRecords] ([BookingId]);

CREATE UNIQUE INDEX [IX_PaymentRecords_ProviderReference] ON [PaymentRecords] ([ProviderReference]);

CREATE INDEX [IX_RefundRecords_PaymentId] ON [RefundRecords] ([PaymentId]);

CREATE UNIQUE INDEX [IX_SlotAllocationRecords_BookingId] ON [SlotAllocationRecords] ([BookingId]);

CREATE UNIQUE INDEX [IX_UserRecords_Email] ON [UserRecords] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261109104752_InitialFoundation', N'10.0.14');

COMMIT;
GO

