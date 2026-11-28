using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Gym.Migrations
{
    /// <inheritdoc />
    public partial class FixEntitiesSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Trainers_PhoneNumber",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Traineer_Email",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Traineer_PhoneNumber",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "SessionCapacityCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "SessionEndDateCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "PlanDurationCheck",
                table: "Plans");

            migrationBuilder.DropIndex(
                name: "IX_Members_PhoneNumber",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Member_Email",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Member_PhoneNumber",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Plans");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Plans");

            migrationBuilder.RenameColumn(
                name: "Speciality",
                table: "Trainers",
                newName: "Specialties");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Trainers",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Members",
                newName: "Phone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                table: "Trainers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Plans",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Memberships",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Memberships",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddCheckConstraint(
                name: "CK_Trainer_Email",
                table: "Trainers",
                sql: "Email LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Trainer_Phone",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND Phone LIKE '01[0125]%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Session_Capacity",
                table: "Sessions",
                sql: "Capacity BETWEEN 1 AND 25");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Session_Dates",
                table: "Sessions",
                sql: "EndDate > StartDate");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Plan_DurationDays",
                table: "Plans",
                sql: "DurationDays BETWEEN 1 AND 365");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Member_Email",
                table: "Members",
                sql: "Email LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Member_Phone",
                table: "Members",
                sql: "LEN(Phone) = 11 AND Phone LIKE '01[0125]%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Trainer_Email",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Trainer_Phone",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Session_Capacity",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Session_Dates",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Plan_DurationDays",
                table: "Plans");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Member_Email",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Member_Phone",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Memberships");

            migrationBuilder.RenameColumn(
                name: "Specialties",
                table: "Trainers",
                newName: "Speciality");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Trainers",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Members",
                newName: "PhoneNumber");

            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                table: "Trainers",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Plans",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Plans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Plans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Trainers_PhoneNumber",
                table: "Trainers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Traineer_Email",
                table: "Trainers",
                sql: "Email LIKE '%@%.%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Traineer_PhoneNumber",
                table: "Trainers",
                sql: "PhoneNumber LIKE '01%' AND LEN(PhoneNumber) = 11");

            migrationBuilder.AddCheckConstraint(
                name: "SessionCapacityCheck",
                table: "Sessions",
                sql: "Capacity BETWEEN 1 AND 25");

            migrationBuilder.AddCheckConstraint(
                name: "SessionEndDateCheck",
                table: "Sessions",
                sql: "EndDate > StartDate");

            migrationBuilder.AddCheckConstraint(
                name: "PlanDurationCheck",
                table: "Plans",
                sql: "DurationDays BETWEEN 1 AND 365");

            migrationBuilder.CreateIndex(
                name: "IX_Members_PhoneNumber",
                table: "Members",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Member_Email",
                table: "Members",
                sql: "Email LIKE '%@%.%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Member_PhoneNumber",
                table: "Members",
                sql: "PhoneNumber LIKE '01%' AND LEN(PhoneNumber) = 11");
        }
    }
}
