using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NZWalks.Migrations;

/// <inheritdoc />
public partial class _20261211120627_Nomealteracoes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "LenghtInKm",
            table: "Walks",
            newName: "LengthInKm");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "LengthInKm",
            table: "Walks",
            newName: "LenghtInKm");
    }
}
