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

CREATE TABLE [CategoryType] (
    [CategoryTypeId] int NOT NULL IDENTITY,
    [TypeName] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_CategoryType] PRIMARY KEY ([CategoryTypeId])
);
GO

CREATE TABLE [Cities] (
    [CityId] int NOT NULL IDENTITY,
    [CityName] nvarchar(100) NOT NULL,
    [DistrictName] nvarchar(100) NOT NULL DEFAULT N'',
    CONSTRAINT [PK_Cities] PRIMARY KEY ([CityId])
);
GO

CREATE TABLE [RealEstateType] (
    [RealEstateTypeId] int NOT NULL IDENTITY,
    [TypeName] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_RealEstateType] PRIMARY KEY ([RealEstateTypeId])
);
GO

CREATE TABLE [UserRoles] (
    [UsersRoleId] int NOT NULL IDENTITY,
    [RoleName] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UsersRoleId])
);
GO

CREATE TABLE [Category] (
    [CategoriesId] int NOT NULL IDENTITY,
    [CategoryName] nvarchar(100) NOT NULL,
    [CategoryTypeId] int NOT NULL,
    [ParentCategoryId] int NULL,
    CONSTRAINT [PK_Category] PRIMARY KEY ([CategoriesId]),
    CONSTRAINT [FK_Category_CategoryType_CategoryTypeId] FOREIGN KEY ([CategoryTypeId]) REFERENCES [CategoryType] ([CategoryTypeId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Category_Category_ParentCategoryId] FOREIGN KEY ([ParentCategoryId]) REFERENCES [Category] ([CategoriesId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [UserRoleId] int NOT NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit),
    [FullName] nvarchar(255) NOT NULL,
    [UserName] nvarchar(255) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Salt] nvarchar(max) NOT NULL,
    [Email] nvarchar(255) NOT NULL,
    [Phone] nvarchar(50) NOT NULL,
    [ProfilePicture] nvarchar(max) NULL,
    [FacebookUrl] nvarchar(max) NULL,
    [InstagramUrl] nvarchar(max) NULL,
    [XUrl] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [LastUpdatedAt] datetime2 NULL,
    [DeletedAt] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_UserRoles_UserRoleId] FOREIGN KEY ([UserRoleId]) REFERENCES [UserRoles] ([UsersRoleId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [AboutMe] (
    [AboutMeId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Bio] nvarchar(max) NOT NULL,
    [ProfileImageUrl] nvarchar(max) NOT NULL,
    [YearsOfExperience] int NOT NULL,
    [SocialURL_LinkedIn] nvarchar(max) NULL,
    [SocialURL_Instagram] nvarchar(max) NULL,
    [SocialURL_X] nvarchar(max) NULL,
    [SocialURL_Facebook] nvarchar(max) NULL,
    CONSTRAINT [PK_AboutMe] PRIMARY KEY ([AboutMeId]),
    CONSTRAINT [FK_AboutMe_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Posts] (
    [PostId] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [ViewCount] int NOT NULL DEFAULT 0,
    [AuthorId] int NOT NULL,
    [Status] nvarchar(50) NOT NULL DEFAULT N'Draft',
    [Title] nvarchar(255) NOT NULL,
    [Slug] nvarchar(255) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [Summary] nvarchar(500) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [IsPublished] bit NOT NULL DEFAULT CAST(0 AS bit),
    [CreatedAt] datetime2 NOT NULL,
    [LastUpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Posts] PRIMARY KEY ([PostId]),
    CONSTRAINT [FK_Posts_Category_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Category] ([CategoriesId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Posts_Users_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [PropertyEvaluations] (
    [EvaluationId] int NOT NULL IDENTITY,
    [ConsultantId] int NOT NULL,
    [UserId] int NULL,
    [ClientName] nvarchar(255) NOT NULL,
    [ClientContact] nvarchar(255) NOT NULL,
    [PropertyType] nvarchar(100) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Typology] nvarchar(50) NOT NULL,
    [Area] decimal(18,2) NOT NULL,
    [Condition] nvarchar(100) NOT NULL,
    [VisitPreference] nvarchar(max) NULL,
    [Status] nvarchar(50) NOT NULL DEFAULT N'Pending',
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_PropertyEvaluations] PRIMARY KEY ([EvaluationId]),
    CONSTRAINT [FK_PropertyEvaluations_Users_ConsultantId] FOREIGN KEY ([ConsultantId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PropertyEvaluations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId])
);
GO

CREATE TABLE [RealEstate] (
    [RealEstateId] int NOT NULL IDENTITY,
    [RealEstateTypeId] int NOT NULL,
    [ConsultantId] int NOT NULL,
    [CityId] int NOT NULL,
    [Title] nvarchar(255) NOT NULL,
    [Description] nvarchar(max) NULL,
    [ThumbnailUrl] nvarchar(max) NULL,
    [ExternalSourceUrl] nvarchar(max) NULL,
    [ExternalReferenceId] nvarchar(100) NULL,
    [Price] decimal(18,2) NOT NULL,
    [Currency] nvarchar(10) NOT NULL DEFAULT N'EUR',
    [Address] nvarchar(100) NOT NULL,
    [Address_Number] nvarchar(10) NOT NULL,
    [Address_City] nvarchar(50) NOT NULL,
    [PostalCode] nvarchar(20) NOT NULL,
    [Address_Country] nvarchar(50) NOT NULL,
    [Address_Complement] nvarchar(50) NULL,
    [Status] nvarchar(50) NOT NULL DEFAULT N'Available',
    [IsFeatured] bit NOT NULL DEFAULT CAST(0 AS bit),
    [CreatedAt] datetime2 NOT NULL,
    [LastCheckDate] datetime2 NOT NULL,
    CONSTRAINT [PK_RealEstate] PRIMARY KEY ([RealEstateId]),
    CONSTRAINT [FK_RealEstate_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([CityId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RealEstate_RealEstateType_RealEstateTypeId] FOREIGN KEY ([RealEstateTypeId]) REFERENCES [RealEstateType] ([RealEstateTypeId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RealEstate_Users_ConsultantId] FOREIGN KEY ([ConsultantId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Testimonials] (
    [TestimonialId] int NOT NULL IDENTITY,
    [ConsultantId] int NOT NULL,
    [ClientName] nvarchar(255) NOT NULL,
    [TestimonialText] nvarchar(max) NOT NULL,
    [Rating] int NOT NULL,
    [IsVisible] bit NOT NULL DEFAULT CAST(0 AS bit),
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Testimonials] PRIMARY KEY ([TestimonialId]),
    CONSTRAINT [FK_Testimonials_Users_ConsultantId] FOREIGN KEY ([ConsultantId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [UserSettings] (
    [UserSettingsId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Theme] nvarchar(50) NOT NULL DEFAULT N'Light',
    [Language] nvarchar(10) NOT NULL DEFAULT N'pt-PT',
    [ReceiveNotifications] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK_UserSettings] PRIMARY KEY ([UserSettingsId]),
    CONSTRAINT [FK_UserSettings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Comments] (
    [CommentsId] int NOT NULL IDENTITY,
    [RealEstateId] int NOT NULL,
    [UserId] int NOT NULL,
    [CommentText] nvarchar(max) NOT NULL,
    [OriginalComment] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [LastUpdatedAt] datetime2 NOT NULL,
    [IsEdited] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    [ParentCommentId] int NULL,
    CONSTRAINT [PK_Comments] PRIMARY KEY ([CommentsId]),
    CONSTRAINT [FK_Comments_Comments_ParentCommentId] FOREIGN KEY ([ParentCommentId]) REFERENCES [Comments] ([CommentsId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Comments_RealEstate_RealEstateId] FOREIGN KEY ([RealEstateId]) REFERENCES [RealEstate] ([RealEstateId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Comments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Favorites] (
    [FavoritesId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [RealEstateId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Favorites] PRIMARY KEY ([FavoritesId]),
    CONSTRAINT [FK_Favorites_RealEstate_RealEstateId] FOREIGN KEY ([RealEstateId]) REFERENCES [RealEstate] ([RealEstateId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Favorites_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Leads] (
    [InquiryId] int NOT NULL IDENTITY,
    [RealEstateId] int NULL,
    [ConsultantId] int NULL,
    [ClientName] nvarchar(255) NOT NULL,
    [ClientEmail] nvarchar(255) NOT NULL,
    [ClientPhone] nvarchar(50) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [Status] nvarchar(50) NOT NULL DEFAULT N'Novo',
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Leads] PRIMARY KEY ([InquiryId]),
    CONSTRAINT [FK_Leads_RealEstate_RealEstateId] FOREIGN KEY ([RealEstateId]) REFERENCES [RealEstate] ([RealEstateId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Leads_Users_ConsultantId] FOREIGN KEY ([ConsultantId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Ratings] (
    [RatingsId] int NOT NULL IDENTITY,
    [RealEstateId] int NOT NULL,
    [UserId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [RatingValue] int NOT NULL,
    CONSTRAINT [PK_Ratings] PRIMARY KEY ([RatingsId]),
    CONSTRAINT [FK_Ratings_RealEstate_RealEstateId] FOREIGN KEY ([RealEstateId]) REFERENCES [RealEstate] ([RealEstateId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Ratings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId])
);
GO

CREATE TABLE [RealEstateCategories] (
    [RealEstateId] int NOT NULL,
    [CategoriesId] int NOT NULL,
    CONSTRAINT [PK_RealEstateCategories] PRIMARY KEY ([RealEstateId], [CategoriesId]),
    CONSTRAINT [FK_RealEstateCategories_Category_CategoriesId] FOREIGN KEY ([CategoriesId]) REFERENCES [Category] ([CategoriesId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RealEstateCategories_RealEstate_RealEstateId] FOREIGN KEY ([RealEstateId]) REFERENCES [RealEstate] ([RealEstateId]) ON DELETE CASCADE
);
GO

CREATE TABLE [RealEstateMedia] (
    [MediaId] int NOT NULL IDENTITY,
    [RealEstateId] int NOT NULL,
    [MediaUrl] nvarchar(max) NOT NULL,
    [MediaType] nvarchar(50) NOT NULL DEFAULT N'image',
    [IsMain] bit NOT NULL DEFAULT CAST(0 AS bit),
    CONSTRAINT [PK_RealEstateMedia] PRIMARY KEY ([MediaId]),
    CONSTRAINT [FK_RealEstateMedia_RealEstate_RealEstateId] FOREIGN KEY ([RealEstateId]) REFERENCES [RealEstate] ([RealEstateId]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_AboutMe_UserId] ON [AboutMe] ([UserId]);
GO

CREATE INDEX [IX_Category_CategoryTypeId] ON [Category] ([CategoryTypeId]);
GO

CREATE INDEX [IX_Category_ParentCategoryId] ON [Category] ([ParentCategoryId]);
GO

CREATE UNIQUE INDEX [IX_CategoryType_TypeName] ON [CategoryType] ([TypeName]);
GO

CREATE INDEX [IX_Comments_ParentCommentId] ON [Comments] ([ParentCommentId]);
GO

CREATE INDEX [IX_Comments_RealEstateId] ON [Comments] ([RealEstateId]);
GO

CREATE INDEX [IX_Comments_UserId] ON [Comments] ([UserId]);
GO

CREATE INDEX [IX_Favorites_RealEstateId] ON [Favorites] ([RealEstateId]);
GO

CREATE UNIQUE INDEX [IX_Favorites_UserId_RealEstateId] ON [Favorites] ([UserId], [RealEstateId]);
GO

CREATE INDEX [IX_Leads_ConsultantId] ON [Leads] ([ConsultantId]);
GO

CREATE INDEX [IX_Leads_RealEstateId] ON [Leads] ([RealEstateId]);
GO

CREATE INDEX [IX_Posts_AuthorId] ON [Posts] ([AuthorId]);
GO

CREATE INDEX [IX_Posts_CategoryId] ON [Posts] ([CategoryId]);
GO

CREATE UNIQUE INDEX [IX_Posts_Slug] ON [Posts] ([Slug]);
GO

CREATE UNIQUE INDEX [IX_Posts_Title] ON [Posts] ([Title]);
GO

CREATE INDEX [IX_PropertyEvaluations_ConsultantId] ON [PropertyEvaluations] ([ConsultantId]);
GO

CREATE INDEX [IX_PropertyEvaluations_UserId] ON [PropertyEvaluations] ([UserId]);
GO

CREATE INDEX [IX_Ratings_RealEstateId] ON [Ratings] ([RealEstateId]);
GO

CREATE UNIQUE INDEX [IX_Ratings_UserId_RealEstateId] ON [Ratings] ([UserId], [RealEstateId]);
GO

CREATE INDEX [IX_RealEstate_CityId] ON [RealEstate] ([CityId]);
GO

CREATE INDEX [IX_RealEstate_ConsultantId] ON [RealEstate] ([ConsultantId]);
GO

CREATE INDEX [IX_RealEstate_RealEstateTypeId] ON [RealEstate] ([RealEstateTypeId]);
GO

CREATE INDEX [IX_RealEstateCategories_CategoriesId] ON [RealEstateCategories] ([CategoriesId]);
GO

CREATE INDEX [IX_RealEstateMedia_RealEstateId] ON [RealEstateMedia] ([RealEstateId]);
GO

CREATE INDEX [IX_Testimonials_ConsultantId] ON [Testimonials] ([ConsultantId]);
GO

CREATE UNIQUE INDEX [IX_UserRoles_RoleName] ON [UserRoles] ([RoleName]);
GO

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO

CREATE UNIQUE INDEX [IX_Users_UserName] ON [Users] ([UserName]);
GO

CREATE INDEX [IX_Users_UserRoleId] ON [Users] ([UserRoleId]);
GO

CREATE UNIQUE INDEX [IX_UserSettings_UserId] ON [UserSettings] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261107142036_InitialCleanArchitecture', N'8.0.0');
GO

COMMIT;
GO

