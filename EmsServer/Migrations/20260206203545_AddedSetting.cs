using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmsServer.Migrations
{
    /// <inheritdoc />
    public partial class AddedSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    IncomeType = table.Column<int>(type: "int", nullable: false),
                    HourlyRate = table.Column<float>(type: "real", nullable: true),
                    MonthlyRate = table.Column<float>(type: "real", nullable: true),
                    HolidayHourlyRate = table.Column<float>(type: "real", nullable: true),
                    ExtraHourlyRate = table.Column<float>(type: "real", nullable: true),
                    MaxAbsenceAllowed = table.Column<int>(type: "int", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSetting", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeSetting");
        }
    }
}
