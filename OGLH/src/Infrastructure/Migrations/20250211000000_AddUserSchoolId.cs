using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OGLH.Infrastructure.Migrations
{
    [Migration("20250211000000_AddUserSchoolId")]
    public partial class AddUserSchoolId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "Users",
                type: "integer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Users");
        }
    }
}
