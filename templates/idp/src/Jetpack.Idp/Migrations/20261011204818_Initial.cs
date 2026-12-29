using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Jetpack.Idp.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Subject = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserClaim",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaim_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Active", "ConcurrencyStamp", "Password", "Subject", "UserName" },
                values: new object[,]
                {
                    { new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"), true, "83d17945-9f75-441e-a529-0fd3a14bf688", "password", "2", "Jane" },
                    { new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"), true, "b4f05721-48a3-4f1c-8949-f5078ba05ba5", "password", "1", "John" }
                });

            migrationBuilder.InsertData(
                table: "UserClaim",
                columns: new[] { "Id", "Active", "ConcurrencyStamp", "Type", "UserId", "Value" },
                values: new object[,]
                {
                    { new Guid("83d17945-9f75-441e-a529-0fd3a14bf684"), false, "83d17945-9f75-441e-a529-0fd3a14bf688", "role", new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"), "FreeUser" },
                    { new Guid("83d17945-9f75-441e-a529-0fd3a14bf685"), false, "83d17945-9f75-441e-a529-0fd3a14bf688", "country", new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"), "be" },
                    { new Guid("83d17945-9f75-441e-a529-0fd3a14bf686"), false, "83d17945-9f75-441e-a529-0fd3a14bf688", "family_name", new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"), "Doe" },
                    { new Guid("83d17945-9f75-441e-a529-0fd3a14bf687"), false, "83d17945-9f75-441e-a529-0fd3a14bf688", "given_name", new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"), "Jane" },
                    { new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba6"), false, "b4f05721-48a3-4f1c-8949-f5078ba05ba5", "given_name", new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"), "David" },
                    { new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba7"), false, "b4f05721-48a3-4f1c-8949-f5078ba05ba5", "family_name", new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"), "Doe" },
                    { new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba8"), false, "b4f05721-48a3-4f1c-8949-f5078ba05ba5", "country", new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"), "us" },
                    { new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba9"), false, "b4f05721-48a3-4f1c-8949-f5078ba05ba5", "role", new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"), "PayingUser" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_Subject",
                table: "User",
                column: "Subject",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_UserName",
                table: "User",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserClaim_UserId",
                table: "UserClaim",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserClaim");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
