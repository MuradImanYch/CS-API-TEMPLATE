using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CS_PROJ_TEST_NEW.Migrations
{
    /// <inheritdoc />
    public partial class InitTeams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBL_TEAMS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    COUNTRY_ID = table.Column<int>(type: "int", nullable: false),
                    LEAGUE_ID = table.Column<int>(type: "int", nullable: false),
                    CONTINENT_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_TEAMS", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBL_TEAMS");
        }
    }
}
