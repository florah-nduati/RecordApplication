using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecordApplication.Migrations
{
    public partial class AddMissingUserNameAgeConditional : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add UserName only if it doesn't exist
            migrationBuilder.Sql(@"
IF NOT EXISTS(
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Records' AND COLUMN_NAME = 'UserName')
BEGIN
    ALTER TABLE [Records] ADD [UserName] nvarchar(50) NOT NULL DEFAULT('')
END
");

            // Add Age only if it doesn't exist
            migrationBuilder.Sql(@"
IF NOT EXISTS(
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Records' AND COLUMN_NAME = 'Age')
BEGIN
    ALTER TABLE [Records] ADD [Age] int NOT NULL DEFAULT(0)
END
");

            // Copy existing Name -> UserName when applicable
            migrationBuilder.Sql(@"
IF EXISTS(
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Records' AND COLUMN_NAME = 'Name')
BEGIN
    UPDATE Records SET UserName = Name WHERE Name IS NOT NULL AND (UserName IS NULL OR UserName = '')
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop Age if exists
            migrationBuilder.Sql(@"
IF EXISTS(
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Records' AND COLUMN_NAME = 'Age')
BEGIN
    ALTER TABLE [Records] DROP COLUMN [Age]
END
");

            // Drop UserName if exists
            migrationBuilder.Sql(@"
IF EXISTS(
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Records' AND COLUMN_NAME = 'UserName')
BEGIN
    ALTER TABLE [Records] DROP COLUMN [UserName]
END
");
        }
    }
}
