using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PizzaExpress.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FourthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename the column only if the Description column exists
            migrationBuilder.Sql(@"
IF EXISTS (
 SELECT 1 FROM sys.columns
 WHERE Name = 'Description'
 AND Object_ID = OBJECT_ID(N'dbo.Pizzas')
)
BEGIN
 EXEC sp_rename 'dbo.Pizzas.Description', 'Ingredients', 'COLUMN';
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (
 SELECT 1 FROM sys.columns
 WHERE Name = 'Ingredients'
 AND Object_ID = OBJECT_ID(N'dbo.Pizzas')
)
BEGIN
 EXEC sp_rename 'dbo.Pizzas.Ingredients', 'Description', 'COLUMN';
END
");
        }
    }
}
