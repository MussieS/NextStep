using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NextStep.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddOpportunityEligibilityRequirements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EarliestGraduationDate",
                table: "Opportunities",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibleMajors",
                table: "Opportunities",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LatestGraduationDate",
                table: "Opportunities",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinimumActuarialExams",
                table: "Opportunities",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MinimumGPA",
                table: "Opportunities",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResidencyRequirement",
                table: "Opportunities",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WorkAuthorizationRequirement",
                table: "Opportunities",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarliestGraduationDate",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "EligibleMajors",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "LatestGraduationDate",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MinimumActuarialExams",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MinimumGPA",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "ResidencyRequirement",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "WorkAuthorizationRequirement",
                table: "Opportunities");
        }
    }
}
