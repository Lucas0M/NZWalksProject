using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.Migrations;

/// <inheritdoc />
public partial class _20261210204620_SeedingDataforDifficultyandRegion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Difficulties",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("11eac7d6-d263-4aa5-8940-0fef9c42914d"), "Easy" },
                { new Guid("50b25498-fc8a-459d-816a-de45b1972945"), "Medium" },
                { new Guid("62c85563-373c-4caf-b278-b53c3ada2218"), "Hard" }
            });

        migrationBuilder.InsertData(
            table: "Regions",
            columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
            values: new object[,]
            {
                { new Guid("46089352-408d-49d3-93b0-a1d70c893555"), "VLL", "Villa Region", "image-pexels.com/1231134512" },
                { new Guid("5da11a8e-6a39-40e3-ace1-69fd4a5b28b4"), "LYT", "Loyalt Region", "image-pexels.com/53445354g" },
                { new Guid("81b12d4c-6e51-48d7-9119-974ca9f526ab"), "KTO", "Kato Region", null },
                { new Guid("a245cb84-c9da-4d97-bfac-6d23aa05f708"), "ACK", "Auckland Region", "image-pexels.com/51972983891" },
                { new Guid("b9a413ee-1433-42fc-9cf2-832e7134ba67"), "MRW", "Morrow Region", null },
                { new Guid("cf1dc48e-4bc8-44ae-9699-5cd88dbc48d2"), "PRS", "Persian Region", "image-pexels.com/128y3h1y345" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Difficulties",
            keyColumn: "Id",
            keyValue: new Guid("11eac7d6-d263-4aa5-8940-0fef9c42914d"));

        migrationBuilder.DeleteData(
            table: "Difficulties",
            keyColumn: "Id",
            keyValue: new Guid("50b25498-fc8a-459d-816a-de45b1972945"));

        migrationBuilder.DeleteData(
            table: "Difficulties",
            keyColumn: "Id",
            keyValue: new Guid("62c85563-373c-4caf-b278-b53c3ada2218"));

        migrationBuilder.DeleteData(
            table: "Regions",
            keyColumn: "Id",
            keyValue: new Guid("46089352-408d-49d3-93b0-a1d70c893555"));

        migrationBuilder.DeleteData(
            table: "Regions",
            keyColumn: "Id",
            keyValue: new Guid("5da11a8e-6a39-40e3-ace1-69fd4a5b28b4"));

        migrationBuilder.DeleteData(
            table: "Regions",
            keyColumn: "Id",
            keyValue: new Guid("81b12d4c-6e51-48d7-9119-974ca9f526ab"));

        migrationBuilder.DeleteData(
            table: "Regions",
            keyColumn: "Id",
            keyValue: new Guid("a245cb84-c9da-4d97-bfac-6d23aa05f708"));

        migrationBuilder.DeleteData(
            table: "Regions",
            keyColumn: "Id",
            keyValue: new Guid("b9a413ee-1433-42fc-9cf2-832e7134ba67"));

        migrationBuilder.DeleteData(
            table: "Regions",
            keyColumn: "Id",
            keyValue: new Guid("cf1dc48e-4bc8-44ae-9699-5cd88dbc48d2"));
    }
}
