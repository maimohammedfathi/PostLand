using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PostLandInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixImageUrlAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: new Guid("6313179f-7837-473a-a4d5-a5571b43e6a6"));

            migrationBuilder.RenameColumn(
                name: "ImagUrl",
                table: "Posts",
                newName: "ImageUrl");

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("6313179f-7837-473a-a4d5-a5571b43e6a6"), "Action" });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "CategoryId", "Content", "ImageUrl", "Title" },
                values: new object[] { new Guid("a1a6a7e2-3c2f-4a94-b72c-9d46818a6f10"), new Guid("b0788d2f-8003-43c1-92a4-edc76a7c5dde"), "Lorem ipsum dolor sit amet, consectetur adipiscing elit...", "https://api.khalidessaadani.com/uploads/articles_bg.jpg", "Introduction to CQRS and Mediator Patterns" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("6313179f-7837-473a-a4d5-a5571b43e6a6"));

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: new Guid("a1a6a7e2-3c2f-4a94-b72c-9d46818a6f10"));

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Posts",
                newName: "ImagUrl");

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "CategoryId", "Content", "ImagUrl", "Title" },
                values: new object[] { new Guid("6313179f-7837-473a-a4d5-a5571b43e6a6"), new Guid("b0788d2f-8003-43c1-92a4-edc76a7c5dde"), "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat", "https://api.khalidessaadani.com/uploads/articles_bg.jpg", "Introduction to CQRS and Mediator Patterns" });
        }
    }
}
