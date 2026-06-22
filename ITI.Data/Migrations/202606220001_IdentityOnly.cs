using ITI.Data.DbContext;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ITI.Data.Migrations;

/// <summary>Creates Identity tables only. Existing Database First ITI tables are never created or changed here.</summary>
[DbContext(typeof(ITIContext))]
[Migration("202606220001_IdentityOnly")]
public class IdentityOnly : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
IF OBJECT_ID(N'[AspNetRoles]', N'U') IS NULL
CREATE TABLE [AspNetRoles] (
 [Id] nvarchar(450) NOT NULL PRIMARY KEY,[Name] nvarchar(256) NULL,[NormalizedName] nvarchar(256) NULL,
 [ConcurrencyStamp] nvarchar(max) NULL);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='RoleNameIndex') CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles]([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

IF OBJECT_ID(N'[AspNetUsers]', N'U') IS NULL
CREATE TABLE [AspNetUsers] (
 [Id] nvarchar(450) NOT NULL PRIMARY KEY,[FullName] nvarchar(100) NOT NULL,[StudentId] int NULL,[InstructorId] int NULL,
 [UserName] nvarchar(256) NULL,[NormalizedUserName] nvarchar(256) NULL,[Email] nvarchar(256) NULL,[NormalizedEmail] nvarchar(256) NULL,
 [EmailConfirmed] bit NOT NULL,[PasswordHash] nvarchar(max) NULL,[SecurityStamp] nvarchar(max) NULL,[ConcurrencyStamp] nvarchar(max) NULL,
 [PhoneNumber] nvarchar(max) NULL,[PhoneNumberConfirmed] bit NOT NULL,[TwoFactorEnabled] bit NOT NULL,[LockoutEnd] datetimeoffset NULL,
 [LockoutEnabled] bit NOT NULL,[AccessFailedCount] int NOT NULL,
 CONSTRAINT [FK_AspNetUsers_Student_StudentId] FOREIGN KEY([StudentId]) REFERENCES [Student]([St_Id]),
 CONSTRAINT [FK_AspNetUsers_Instructor_InstructorId] FOREIGN KEY([InstructorId]) REFERENCES [Instructor]([Ins_Id]));
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UserNameIndex') CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers]([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='EmailIndex') CREATE INDEX [EmailIndex] ON [AspNetUsers]([NormalizedEmail]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_AspNetUsers_StudentId') CREATE UNIQUE INDEX [IX_AspNetUsers_StudentId] ON [AspNetUsers]([StudentId]) WHERE [StudentId] IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_AspNetUsers_InstructorId') CREATE UNIQUE INDEX [IX_AspNetUsers_InstructorId] ON [AspNetUsers]([InstructorId]) WHERE [InstructorId] IS NOT NULL;

IF OBJECT_ID(N'[AspNetRoleClaims]', N'U') IS NULL CREATE TABLE [AspNetRoleClaims] ([Id] int IDENTITY NOT NULL PRIMARY KEY,[RoleId] nvarchar(450) NOT NULL,[ClaimType] nvarchar(max) NULL,[ClaimValue] nvarchar(max) NULL,CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE);
IF OBJECT_ID(N'[AspNetUserClaims]', N'U') IS NULL CREATE TABLE [AspNetUserClaims] ([Id] int IDENTITY NOT NULL PRIMARY KEY,[UserId] nvarchar(450) NOT NULL,[ClaimType] nvarchar(max) NULL,[ClaimValue] nvarchar(max) NULL,CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE);
IF OBJECT_ID(N'[AspNetUserLogins]', N'U') IS NULL CREATE TABLE [AspNetUserLogins] ([LoginProvider] nvarchar(450) NOT NULL,[ProviderKey] nvarchar(450) NOT NULL,[ProviderDisplayName] nvarchar(max) NULL,[UserId] nvarchar(450) NOT NULL,CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY([LoginProvider],[ProviderKey]),CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE);
IF OBJECT_ID(N'[AspNetUserRoles]', N'U') IS NULL CREATE TABLE [AspNetUserRoles] ([UserId] nvarchar(450) NOT NULL,[RoleId] nvarchar(450) NOT NULL,CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY([UserId],[RoleId]),CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE,CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE);
IF OBJECT_ID(N'[AspNetUserTokens]', N'U') IS NULL CREATE TABLE [AspNetUserTokens] ([UserId] nvarchar(450) NOT NULL,[LoginProvider] nvarchar(450) NOT NULL,[Name] nvarchar(450) NOT NULL,[Value] nvarchar(max) NULL,CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY([UserId],[LoginProvider],[Name]),CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_AspNetRoleClaims_RoleId') CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims]([RoleId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_AspNetUserClaims_UserId') CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims]([UserId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_AspNetUserLogins_UserId') CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins]([UserId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_AspNetUserRoles_RoleId') CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles]([RoleId]);
""");

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
DROP TABLE IF EXISTS [AspNetRoleClaims]; DROP TABLE IF EXISTS [AspNetUserClaims]; DROP TABLE IF EXISTS [AspNetUserLogins];
DROP TABLE IF EXISTS [AspNetUserRoles]; DROP TABLE IF EXISTS [AspNetUserTokens]; DROP TABLE IF EXISTS [AspNetRoles]; DROP TABLE IF EXISTS [AspNetUsers];
""");
}
