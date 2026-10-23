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
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN

    IF OBJECT_ID(N'[product].[Products]', N'U') IS NOT NULL
       OR OBJECT_ID(N'[seller].[Inventories]', N'U') IS NOT NULL
       OR OBJECT_ID(N'[user].[Users]', N'U') IS NOT NULL
    BEGIN
        THROW 51000, 'Legacy schema detected. InitialBookstore requires an empty database. Review docs/DATABASE.md before converting existing data.', 1;
    END
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'user') IS NULL EXEC(N'CREATE SCHEMA [user];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'catalog') IS NULL EXEC(N'CREATE SCHEMA [catalog];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'category') IS NULL EXEC(N'CREATE SCHEMA [category];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'address') IS NULL EXEC(N'CREATE SCHEMA [address];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'comment') IS NULL EXEC(N'CREATE SCHEMA [comment];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'seller') IS NULL EXEC(N'CREATE SCHEMA [seller];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'order') IS NULL EXEC(N'CREATE SCHEMA [order];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    IF SCHEMA_ID(N'role') IS NULL EXEC(N'CREATE SCHEMA [role];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [Banners] (
        [Id] bigint NOT NULL IDENTITY,
        [Link] nvarchar(500) NOT NULL,
        [ImageName] nvarchar(120) NOT NULL,
        [BannerPosition] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Banners] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [category].[Categories] (
        [Id] bigint NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Slug] nvarchar(200) NOT NULL,
        [MetaTitle] nvarchar(500) NOT NULL,
        [MetaDescription] nvarchar(500) NOT NULL,
        [MetaKeyWords] nvarchar(500) NOT NULL,
        [IndexPage] bit NOT NULL,
        [Canonical] nvarchar(500) NOT NULL,
        [Schema] nvarchar(max) NOT NULL,
        [ParentId] bigint NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Categories_Categories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [category].[Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [role].[Roles] (
        [Id] bigint NOT NULL IDENTITY,
        [Title] nvarchar(60) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [Sliders] (
        [Id] bigint NOT NULL IDENTITY,
        [Title] nvarchar(120) NOT NULL,
        [Link] nvarchar(500) NOT NULL,
        [ImageName] nvarchar(120) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Sliders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [address].[States] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_States] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[Users] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(80) NULL,
        [Family] nvarchar(80) NULL,
        [AvatarName] nvarchar(120) NOT NULL,
        [PhoneNumber] nvarchar(11) NULL,
        [Email] nvarchar(256) NOT NULL,
        [Password] nvarchar(512) NOT NULL,
        [Gender] int NOT NULL,
        [Version] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [catalog].[Books] (
        [Id] bigint NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [ImageName] nvarchar(110) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [CategoryId] bigint NOT NULL,
        [SubCategoryId] bigint NOT NULL,
        [SecondarySubCategoryId] bigint NOT NULL,
        [Slug] nvarchar(200) NOT NULL,
        [SeoData_MetaTitle] nvarchar(500) NOT NULL,
        [SeoData_MetaDescription] nvarchar(500) NOT NULL,
        [SeoData_MetaKeyWords] nvarchar(500) NOT NULL,
        [SeoData_IndexPage] bit NOT NULL,
        [SeoData_Canonical] nvarchar(2000) NOT NULL,
        [SeoData_Schema] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Books] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Books_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [category].[Categories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Books_Categories_SecondarySubCategoryId] FOREIGN KEY ([SecondarySubCategoryId]) REFERENCES [category].[Categories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Books_Categories_SubCategoryId] FOREIGN KEY ([SubCategoryId]) REFERENCES [category].[Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [role].[RolePermissions] (
        [Id] bigint NOT NULL IDENTITY,
        [RoleId] bigint NOT NULL,
        [Permission] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleId], [Id]),
        CONSTRAINT [FK_RolePermissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [role].[Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [address].[Cities] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(450) NOT NULL,
        [StateId] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Cities] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cities_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [address].[States] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [order].[Orders] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [Status] int NOT NULL,
        [PaymentStatus] int NOT NULL,
        [Discount_DiscountTitle] nvarchar(100) NULL,
        [Discount_DiscountAmount] decimal(18,2) NULL,
        [ShippingMethod_ShipingType] nvarchar(100) NULL,
        [ShippingMethod_ShippingCost] decimal(18,2) NULL,
        [PaymentReference] nvarchar(150) NULL,
        [ReservationExpiresAt] datetime2 NULL,
        [Version] bigint NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [seller].[Sellers] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [ShopName] nvarchar(200) NOT NULL,
        [NationalCode] varchar(10) NOT NULL,
        [SellerStatus] int NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [Version] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Sellers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Sellers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[UserRoles] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [RoleId] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [role].[Roles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[WalletAccounts] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [Balance] decimal(18,2) NOT NULL,
        [Version] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_WalletAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_WalletAccounts_Balance] CHECK ([Balance] >= 0),
        CONSTRAINT [FK_WalletAccounts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[Wishlists] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [Version] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Wishlists] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Wishlists_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [catalog].[BookAuthors] (
        [Name] nvarchar(200) NOT NULL,
        [BookId] bigint NOT NULL,
        CONSTRAINT [PK_BookAuthors] PRIMARY KEY ([BookId], [Name]),
        CONSTRAINT [FK_BookAuthors_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [catalog].[BookEditions] (
        [Id] bigint NOT NULL IDENTITY,
        [BookId] bigint NOT NULL,
        [Isbn] varchar(13) NULL,
        [Publisher] nvarchar(200) NOT NULL,
        [Translator] nvarchar(200) NULL,
        [Language] nvarchar(50) NOT NULL,
        [PublicationYear] int NOT NULL,
        [EditionNumber] int NOT NULL,
        [PageCount] int NOT NULL,
        [Format] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_BookEditions] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BookEditions_Format] CHECK ([Format] BETWEEN 0 AND 2),
        CONSTRAINT [CK_BookEditions_Numbers] CHECK ([PageCount] > 0 AND [EditionNumber] > 0 AND [PublicationYear] BETWEEN 1 AND 9999),
        CONSTRAINT [FK_BookEditions_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [catalog].[BookImages] (
        [Id] bigint NOT NULL IDENTITY,
        [BookId] bigint NOT NULL,
        [ImageName] nvarchar(100) NOT NULL,
        [Sequence] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_BookImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BookImages_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [catalog].[BookSpecifications] (
        [Id] bigint NOT NULL IDENTITY,
        [BookId] bigint NOT NULL,
        [Key] nvarchar(50) NOT NULL,
        [Value] nvarchar(100) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_BookSpecifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BookSpecifications_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [comment].[Comments] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [BookId] bigint NOT NULL,
        [Text] nvarchar(4000) NOT NULL,
        [CommentStatus] int NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Comments_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Comments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[Addresses] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [CityId] bigint NOT NULL,
        [PostalCode] nvarchar(10) NOT NULL,
        [PostalAddress] nvarchar(500) NOT NULL,
        [PhoneNumber] nvarchar(11) NOT NULL,
        [Name] nvarchar(50) NOT NULL,
        [Family] nvarchar(50) NOT NULL,
        [NationalCode] nvarchar(10) NOT NULL,
        [ActiveAddress] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Addresses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Addresses_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [address].[Cities] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Addresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [order].[OrderAddresses] (
        [OrderId] bigint NOT NULL,
        [CityId] bigint NOT NULL,
        [PostalCode] nvarchar(10) NOT NULL,
        [PostalAddress] nvarchar(500) NOT NULL,
        [PhoneNumber] nvarchar(11) NOT NULL,
        [Name] nvarchar(50) NOT NULL,
        [Family] nvarchar(50) NOT NULL,
        [NationalCode] nvarchar(10) NOT NULL,
        CONSTRAINT [PK_OrderAddresses] PRIMARY KEY ([OrderId]),
        CONSTRAINT [FK_OrderAddresses_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [address].[Cities] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrderAddresses_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [order].[Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [order].[OrderShipments] (
        [Id] bigint NOT NULL IDENTITY,
        [SellerId] bigint NOT NULL,
        [ShippingCost] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [TrackingCode] nvarchar(100) NULL,
        [OrderId] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_OrderShipments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrderShipments_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [order].[Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[WalletEntries] (
        [TransactionId] uniqueidentifier NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [WalletType] int NOT NULL,
        [IsFinally] bit NOT NULL,
        [FinallyDate] datetime2 NULL,
        [Reference] nvarchar(150) NULL,
        [WalletAccountId] bigint NOT NULL,
        CONSTRAINT [PK_WalletEntries] PRIMARY KEY ([TransactionId]),
        CONSTRAINT [CK_WalletEntries_Amount] CHECK ([Price] > 0),
        CONSTRAINT [FK_WalletEntries_WalletAccounts_WalletAccountId] FOREIGN KEY ([WalletAccountId]) REFERENCES [user].[WalletAccounts] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [seller].[Listings] (
        [Id] bigint NOT NULL IDENTITY,
        [SellerId] bigint NOT NULL,
        [BookEditionId] bigint NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Count] int NOT NULL,
        [DiscountPercentage] int NULL,
        [Condition] int NOT NULL,
        [ConditionDescription] nvarchar(2000) NOT NULL,
        [ActualImageName] nvarchar(120) NULL,
        [IsActive] bit NOT NULL,
        [Version] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Listings] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Listings_Condition] CHECK ([Condition] BETWEEN 0 AND 4 AND ([Condition] = 0 OR [ActualImageName] IS NOT NULL)),
        CONSTRAINT [CK_Listings_Discount] CHECK ([DiscountPercentage] IS NULL OR [DiscountPercentage] BETWEEN 0 AND 99),
        CONSTRAINT [CK_Listings_StockPrice] CHECK ([Count] >= 0 AND [Price] > 0),
        CONSTRAINT [FK_Listings_BookEditions_BookEditionId] FOREIGN KEY ([BookEditionId]) REFERENCES [catalog].[BookEditions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Listings_Sellers_SellerId] FOREIGN KEY ([SellerId]) REFERENCES [seller].[Sellers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [user].[WishlistItems] (
        [Id] uniqueidentifier NOT NULL,
        [BookId] bigint NOT NULL,
        [BookEditionId] bigint NULL,
        [MaximumPrice] decimal(18,2) NULL,
        [WorstAcceptableCondition] int NULL,
        [WishlistId] bigint NOT NULL,
        CONSTRAINT [PK_WishlistItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WishlistItems_BookEditions_BookEditionId] FOREIGN KEY ([BookEditionId]) REFERENCES [catalog].[BookEditions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_WishlistItems_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_WishlistItems_Wishlists_WishlistId] FOREIGN KEY ([WishlistId]) REFERENCES [user].[Wishlists] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [order].[OrderItems] (
        [Id] bigint NOT NULL IDENTITY,
        [OrderId] bigint NOT NULL,
        [ListingId] bigint NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Count] int NOT NULL,
        [Book_BookId] bigint NOT NULL,
        [Book_BookEditionId] bigint NOT NULL,
        [Book_SellerId] bigint NOT NULL,
        [Book_Title] nvarchar(200) NOT NULL,
        [Book_Isbn] nvarchar(13) NULL,
        [Book_Publisher] nvarchar(200) NOT NULL,
        [Book_Translator] nvarchar(200) NULL,
        [Book_ShopName] nvarchar(200) NOT NULL,
        [Book_Slug] nvarchar(200) NOT NULL,
        [Book_ImageName] nvarchar(120) NOT NULL,
        [Book_Condition] int NOT NULL,
        [Book_ConditionDescription] nvarchar(2000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_OrderItems_QuantityPrice] CHECK ([Count] > 0 AND [Price] > 0),
        CONSTRAINT [FK_OrderItems_Listings_ListingId] FOREIGN KEY ([ListingId]) REFERENCES [seller].[Listings] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [order].[Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE TABLE [seller].[StockReservations] (
        [OrderId] bigint NOT NULL,
        [ListingId] bigint NOT NULL,
        [Quantity] int NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StockReservations] PRIMARY KEY ([ListingId], [OrderId]),
        CONSTRAINT [CK_StockReservations_Quantity] CHECK ([Quantity] > 0),
        CONSTRAINT [FK_StockReservations_Listings_ListingId] FOREIGN KEY ([ListingId]) REFERENCES [seller].[Listings] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_StockReservations_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [order].[Orders] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Addresses_CityId] ON [user].[Addresses] ([CityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Addresses_UserId] ON [user].[Addresses] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_BookEditions_BookId] ON [catalog].[BookEditions] ([BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BookEditions_Isbn] ON [catalog].[BookEditions] ([Isbn]) WHERE [Isbn] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BookImages_BookId_Sequence] ON [catalog].[BookImages] ([BookId], [Sequence]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Books_CategoryId] ON [catalog].[Books] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Books_SecondarySubCategoryId] ON [catalog].[Books] ([SecondarySubCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Books_Slug] ON [catalog].[Books] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Books_SubCategoryId] ON [catalog].[Books] ([SubCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BookSpecifications_BookId_Key] ON [catalog].[BookSpecifications] ([BookId], [Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Categories_ParentId] ON [category].[Categories] ([ParentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_Slug] ON [category].[Categories] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cities_StateId_Name] ON [address].[Cities] ([StateId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Comments_BookId] ON [comment].[Comments] ([BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Comments_UserId] ON [comment].[Comments] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Listings_BookEditionId_IsActive] ON [seller].[Listings] ([BookEditionId], [IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Listings_SellerId] ON [seller].[Listings] ([SellerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_OrderAddresses_CityId] ON [order].[OrderAddresses] ([CityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_OrderItems_ListingId] ON [order].[OrderItems] ([ListingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OrderItems_OrderId_ListingId] ON [order].[OrderItems] ([OrderId], [ListingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Orders_PaymentReference] ON [order].[Orders] ([PaymentReference]) WHERE [PaymentReference] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_Orders_Status_ReservationExpiresAt] ON [order].[Orders] ([Status], [ReservationExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Orders_UserId] ON [order].[Orders] ([UserId]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OrderShipments_OrderId_SellerId] ON [order].[OrderShipments] ([OrderId], [SellerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Title] ON [role].[Roles] ([Title]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Sellers_NationalCode] ON [seller].[Sellers] ([NationalCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Sellers_UserId] ON [seller].[Sellers] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_StockReservations_ExpiresAt] ON [seller].[StockReservations] ([ExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_StockReservations_OrderId] ON [seller].[StockReservations] ([OrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [user].[UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserRoles_UserId_RoleId] ON [user].[UserRoles] ([UserId], [RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [user].[Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Users_PhoneNumber] ON [user].[Users] ([PhoneNumber]) WHERE [PhoneNumber] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WalletAccounts_UserId] ON [user].[WalletAccounts] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_WalletEntries_Reference] ON [user].[WalletEntries] ([Reference]) WHERE [Reference] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_WalletEntries_WalletAccountId] ON [user].[WalletEntries] ([WalletAccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_WishlistItems_BookEditionId] ON [user].[WishlistItems] ([BookEditionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE INDEX [IX_WishlistItems_BookId] ON [user].[WishlistItems] ([BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WishlistItems_WishlistId_BookId_BookEditionId] ON [user].[WishlistItems] ([WishlistId], [BookId], [BookEditionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Wishlists_UserId] ON [user].[Wishlists] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016021932_InitialBookstore'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016021932_InitialBookstore', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN

    IF EXISTS (
        SELECT 1 FROM [order].[OrderItems] i
        LEFT JOIN [catalog].[Books] b ON b.[Id] = i.[Book_BookId]
        LEFT JOIN [catalog].[BookEditions] e ON e.[Id] = i.[Book_BookEditionId]
        LEFT JOIN [seller].[Sellers] s ON s.[Id] = i.[Book_SellerId]
        WHERE b.[Id] IS NULL OR e.[Id] IS NULL OR s.[Id] IS NULL)
        THROW 51001, 'Historical order references are invalid. Review docs/DATABASE.md and repair an approved data copy before applying CompleteDomainRelationships.', 1;
    IF EXISTS (
        SELECT 1 FROM [order].[OrderShipments] sh
        LEFT JOIN [seller].[Sellers] s ON s.[Id] = sh.[SellerId]
        WHERE s.[Id] IS NULL)
        THROW 51002, 'Shipment seller references are invalid. Review docs/DATABASE.md before applying CompleteDomainRelationships.', 1;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [address].[Cities] DROP CONSTRAINT [FK_Cities_States_StateId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [comment].[Comments] DROP CONSTRAINT [FK_Comments_Books_BookId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [comment].[Comments] DROP CONSTRAINT [FK_Comments_Users_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    CREATE INDEX [IX_OrderShipments_SellerId] ON [order].[OrderShipments] ([SellerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    CREATE INDEX [IX_OrderItems_Book_BookEditionId] ON [order].[OrderItems] ([Book_BookEditionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    CREATE INDEX [IX_OrderItems_Book_BookId] ON [order].[OrderItems] ([Book_BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    CREATE INDEX [IX_OrderItems_Book_SellerId] ON [order].[OrderItems] ([Book_SellerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [address].[Cities] ADD CONSTRAINT [FK_Cities_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [address].[States] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [comment].[Comments] ADD CONSTRAINT [FK_Comments_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [comment].[Comments] ADD CONSTRAINT [FK_Comments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [order].[OrderItems] ADD CONSTRAINT [FK_OrderItems_BookEditions_Book_BookEditionId] FOREIGN KEY ([Book_BookEditionId]) REFERENCES [catalog].[BookEditions] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [order].[OrderItems] ADD CONSTRAINT [FK_OrderItems_Books_Book_BookId] FOREIGN KEY ([Book_BookId]) REFERENCES [catalog].[Books] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [order].[OrderItems] ADD CONSTRAINT [FK_OrderItems_Sellers_Book_SellerId] FOREIGN KEY ([Book_SellerId]) REFERENCES [seller].[Sellers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    ALTER TABLE [order].[OrderShipments] ADD CONSTRAINT [FK_OrderShipments_Sellers_SellerId] FOREIGN KEY ([SellerId]) REFERENCES [seller].[Sellers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016081348_CompleteDomainRelationships'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016081348_CompleteDomainRelationships', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN

    IF EXISTS (SELECT 1 FROM [catalog].[BookAuthors])
        THROW 51003, 'Legacy author names require an explicit identity mapping before IntroduceAuthorAggregate. No rows were changed.', 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    ALTER TABLE [catalog].[BookAuthors] DROP CONSTRAINT [PK_BookAuthors];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[catalog].[BookAuthors]') AND [c].[name] = N'Name');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [catalog].[BookAuthors] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [catalog].[BookAuthors] DROP COLUMN [Name];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    ALTER TABLE [catalog].[BookAuthors] ADD [AuthorId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    ALTER TABLE [catalog].[BookAuthors] ADD CONSTRAINT [PK_BookAuthors] PRIMARY KEY ([BookId], [AuthorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    CREATE TABLE [catalog].[Authors] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Slug] nvarchar(200) NOT NULL,
        [Biography] nvarchar(max) NULL,
        [Version] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Authors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    CREATE INDEX [IX_BookAuthors_AuthorId] ON [catalog].[BookAuthors] ([AuthorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Authors_Slug] ON [catalog].[Authors] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    ALTER TABLE [catalog].[BookAuthors] ADD CONSTRAINT [FK_BookAuthors_Authors_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [catalog].[Authors] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017105104_IntroduceAuthorAggregate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261017105104_IntroduceAuthorAggregate', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN

    IF EXISTS (SELECT 1 FROM [user].[WishlistItems])
        THROW 51005, 'WishlistItems requires an explicit Guid-to-long identity mapping before UseLongWishlistItemIdentity. No rows were changed.', 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN
    ALTER TABLE [user].[WishlistItems] DROP CONSTRAINT [PK_WishlistItems];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[user].[WishlistItems]') AND [c].[name] = N'Id');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [user].[WishlistItems] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [user].[WishlistItems] DROP COLUMN [Id];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN
    ALTER TABLE [user].[WishlistItems] ADD [Id] bigint NOT NULL IDENTITY;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN
    ALTER TABLE [user].[WishlistItems] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '1970-01-01T00:00:00.0000000Z';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN
    ALTER TABLE [user].[WishlistItems] ADD CONSTRAINT [PK_WishlistItems] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020120000_UseLongWishlistItemIdentity'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020120000_UseLongWishlistItemIdentity', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    IF SCHEMA_ID(N'security') IS NULL EXEC(N'CREATE SCHEMA [security];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE TABLE [security].[AccessSessions] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] bigint NOT NULL,
        [UserVersion] bigint NOT NULL,
        [AccessHash] nvarchar(64) NOT NULL,
        [RefreshHash] nvarchar(64) NOT NULL,
        [AccessExpiresAt] datetime2 NOT NULL,
        [RefreshExpiresAt] datetime2 NOT NULL,
        [RevokedAt] datetime2 NULL,
        [Version] bigint NOT NULL,
        CONSTRAINT [PK_AccessSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AccessSessions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE TABLE [security].[OwnedUploads] (
        [FileName] nvarchar(120) NOT NULL,
        [Area] nvarchar(50) NOT NULL,
        [UserId] bigint NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_OwnedUploads] PRIMARY KEY ([Area], [FileName]),
        CONSTRAINT [FK_OwnedUploads_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [user].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE TABLE [security].[UsedRefreshTokens] (
        [Hash] nvarchar(64) NOT NULL,
        [SessionId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UsedRefreshTokens] PRIMARY KEY ([Hash]),
        CONSTRAINT [FK_UsedRefreshTokens_AccessSessions_SessionId] FOREIGN KEY ([SessionId]) REFERENCES [security].[AccessSessions] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AccessSessions_AccessHash] ON [security].[AccessSessions] ([AccessHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE INDEX [IX_AccessSessions_RefreshExpiresAt] ON [security].[AccessSessions] ([RefreshExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE INDEX [IX_AccessSessions_UserId] ON [security].[AccessSessions] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE INDEX [IX_OwnedUploads_UserId] ON [security].[OwnedUploads] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    CREATE INDEX [IX_UsedRefreshTokens_SessionId] ON [security].[UsedRefreshTokens] ([SessionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023141038_AddAccessSessionsAndOwnedUploads'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023141038_AddAccessSessionsAndOwnedUploads', N'10.0.13');
END;

COMMIT;
GO

