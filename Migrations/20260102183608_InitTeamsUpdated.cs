using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CS_PROJ_TEST_NEW.Migrations
{
    /// <inheritdoc />
    public partial class InitTeamsUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CONTINENT_ID",
                table: "TBL_TEAMS",
                newName: "ASSOCIATION_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ASSOCIATION_ID",
                table: "TBL_TEAMS",
                newName: "CONTINENT_ID");
        }
    }
}
