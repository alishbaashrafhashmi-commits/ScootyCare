using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scotty_Care.Migrations
{
    /// <inheritdoc />
    public partial class AddMileageRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MileageRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScootyId = table.Column<int>(type: "int", nullable: false),
                    ReadingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Mileage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MileageRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MileageRecords_Scooties_ScootyId",
                        column: x => x.ScootyId,
                        principalTable: "Scooties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MileageRecords_ScootyId",
                table: "MileageRecords",
                column: "ScootyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MileageRecords");
        }
    }
}
