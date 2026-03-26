using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OGLH.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSectionDescriptionToClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Classes_ClassId1",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_AssignmentStatuses_Assignments_AssignmentId1",
                table: "AssignmentStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssignmentStatuses_Users_StudentId1",
                table: "AssignmentStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Users_UserId1",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassJoinCodes_Classes_ClassId1",
                table: "ClassJoinCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Classes_ClassId1",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Users_StudentId1",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaderboard_Classes_ClassId1",
                table: "Leaderboard");

            migrationBuilder.DropIndex(
                name: "IX_Leaderboard_ClassId1",
                table: "Leaderboard");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_ClassId1",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_StudentId1",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_ClassJoinCodes_ClassId1",
                table: "ClassJoinCodes");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserId1",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AssignmentStatuses_AssignmentId1",
                table: "AssignmentStatuses");

            migrationBuilder.DropIndex(
                name: "IX_AssignmentStatuses_StudentId1",
                table: "AssignmentStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_ClassId1",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "ClassId1",
                table: "Leaderboard");

            migrationBuilder.DropColumn(
                name: "ClassId1",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "ClassId1",
                table: "ClassJoinCodes");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "AssignmentId1",
                table: "AssignmentStatuses");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "AssignmentStatuses");

            migrationBuilder.DropColumn(
                name: "ClassId1",
                table: "Assignments");

            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPerson",
                table: "Schools",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Schools",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EstablishedDate",
                table: "Schools",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfficialEmail",
                table: "Schools",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Schools",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Schools",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Classes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Classes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Section",
                table: "Classes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GameConfig",
                table: "Assignments",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ContactPerson",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "EstablishedDate",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "OfficialEmail",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "Section",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "GameConfig",
                table: "Assignments");

            migrationBuilder.AddColumn<int>(
                name: "ClassId1",
                table: "Leaderboard",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClassId1",
                table: "Enrollments",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentId1",
                table: "Enrollments",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClassId1",
                table: "ClassJoinCodes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId1",
                table: "AuditLogs",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssignmentId1",
                table: "AssignmentStatuses",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentId1",
                table: "AssignmentStatuses",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClassId1",
                table: "Assignments",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Leaderboard_ClassId1",
                table: "Leaderboard",
                column: "ClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassId1",
                table: "Enrollments",
                column: "ClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId1",
                table: "Enrollments",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_ClassJoinCodes_ClassId1",
                table: "ClassJoinCodes",
                column: "ClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId1",
                table: "AuditLogs",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentStatuses_AssignmentId1",
                table: "AssignmentStatuses",
                column: "AssignmentId1");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentStatuses_StudentId1",
                table: "AssignmentStatuses",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ClassId1",
                table: "Assignments",
                column: "ClassId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Classes_ClassId1",
                table: "Assignments",
                column: "ClassId1",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignmentStatuses_Assignments_AssignmentId1",
                table: "AssignmentStatuses",
                column: "AssignmentId1",
                principalTable: "Assignments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignmentStatuses_Users_StudentId1",
                table: "AssignmentStatuses",
                column: "StudentId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Users_UserId1",
                table: "AuditLogs",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassJoinCodes_Classes_ClassId1",
                table: "ClassJoinCodes",
                column: "ClassId1",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Classes_ClassId1",
                table: "Enrollments",
                column: "ClassId1",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Users_StudentId1",
                table: "Enrollments",
                column: "StudentId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaderboard_Classes_ClassId1",
                table: "Leaderboard",
                column: "ClassId1",
                principalTable: "Classes",
                principalColumn: "Id");
        }
    }
}
