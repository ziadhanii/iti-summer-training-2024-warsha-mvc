using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Warsha_MVC.Data.Migrations;

/// <inheritdoc />
public partial class _20261222191656_UniqueEnrollmentPerStudentCourse : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // An existing database may already hold duplicates, and the unique index
        // cannot be created over them, so keep the oldest row of each pair first.
        migrationBuilder.Sql(
            "DELETE FROM [Enrollments] WHERE [Id] NOT IN (SELECT MIN([Id]) FROM [Enrollments] GROUP BY [StudentId], [CourseId])");

        migrationBuilder.DropIndex(
            name: "IX_Enrollments_StudentId",
            table: "Enrollments");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_StudentId_CourseId",
            table: "Enrollments",
            columns: new[] { "StudentId", "CourseId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Enrollments_StudentId_CourseId",
            table: "Enrollments");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_StudentId",
            table: "Enrollments",
            column: "StudentId");
    }
}
