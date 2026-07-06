using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WizardWandsView.Migrations
{
    /// <inheritdoc />
    public partial class AddWizardWandsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW vw_WizardWands AS
                SELECT w.Name AS WizardName,
                       w.House AS House,
                       d.Material AS WandMaterial
                FROM Wizards w
                JOIN Wands d ON d.WizardId = w.Id;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_WizardWands;");
        }
    }
}
