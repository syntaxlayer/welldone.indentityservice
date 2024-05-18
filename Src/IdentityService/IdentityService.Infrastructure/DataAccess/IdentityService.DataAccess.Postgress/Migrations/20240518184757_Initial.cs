using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IdentityService.DataAccess.Postgress.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Salt = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "IsActive", "PasswordHash", "Role", "Salt", "UserName" },
                values: new object[,]
                {
                    { new Guid("a24ab827-10a5-47bf-86bd-39adeb89b6c1"), "admin@gmail.com", true, "qKsHCVxmj9xw8NXxQTbM+7oIHgArmo+g7kq36V2XFb4=", "Administrator", "RlooVG8iQKP645SkrEWN6g==", "Admin" },
                    { new Guid("a24ab827-10a5-47bf-86bd-39adeb89b6c2"), "user@gmail.com", true, "aSAU+4Dqb/hh4QmFlfUxEYTxGPWivyVufvKZVJZpLlA=", "User", "Aj+9bk3PidngW6J5FCl5Gg==", "User" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
