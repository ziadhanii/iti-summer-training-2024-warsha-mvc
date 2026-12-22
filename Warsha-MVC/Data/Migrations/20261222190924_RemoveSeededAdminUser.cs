using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Warsha_MVC.Data.Migrations;

/// <inheritdoc />
public partial class _20261222190924_RemoveSeededAdminUser : Migration
{
    /// <summary>
    /// The Identity schema migration seeded a real admin account (ziadhany400@yahoo.com)
    /// into every database created from this repo, and the next migration put it in every
    /// role. That account has no business in a public project, so this migration removes it
    /// and the rows that point at it.
    /// </summary>
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        const string seededUserId = "6eda76f5-6200-4208-9830-3a6b0d22d8fa";

        migrationBuilder.Sql($"DELETE FROM [security].[UserRoles] WHERE [UserId] = '{seededUserId}'");
        migrationBuilder.Sql($"DELETE FROM [security].[UserClaims] WHERE [UserId] = '{seededUserId}'");
        migrationBuilder.Sql($"DELETE FROM [security].[UserLogins] WHERE [UserId] = '{seededUserId}'");
        migrationBuilder.Sql($"DELETE FROM [security].[UserTokens] WHERE [UserId] = '{seededUserId}'");
        migrationBuilder.Sql($"DELETE FROM [security].[Users] WHERE [Id] = '{seededUserId}'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Deliberately not reversible: putting the account back would put the personal
        // email and its password hash back into the repository.
    }
}
