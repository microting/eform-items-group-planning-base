// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class AddingMissingRelationships : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ItemList",
                table: "ItemListVersions",
                newName: "ItemListId");

            migrationBuilder.AddColumn<int>(
                name: "ItemListId",
                table: "ItemVersions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "ItemCaseVersions",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemListId",
                table: "ItemVersions");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "ItemCaseVersions");

            migrationBuilder.RenameColumn(
                name: "ItemListId",
                table: "ItemListVersions",
                newName: "ItemList");
        }
    }
}
