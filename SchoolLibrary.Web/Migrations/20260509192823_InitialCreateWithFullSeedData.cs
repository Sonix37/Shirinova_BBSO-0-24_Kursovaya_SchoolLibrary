using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchoolLibrary.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithFullSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Status",
                value: 1);

            migrationBuilder.InsertData(
                table: "Movements",
                columns: new[] { "Id", "BookId", "IssueDate", "ReturnDate", "StudentId" },
                values: new object[,]
                {
                    { 12, 5, new DateTime(2026, 4, 15, 14, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 22, 16, 45, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 13, 9, new DateTime(2026, 4, 18, 11, 15, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 28, 12, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "ClassNumber", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 6, "9Б", "Анна", "Морозова" },
                    { 7, "10А", "Сергей", "Козлов" },
                    { 8, "8А", "Ольга", "Лебедева" },
                    { 9, "11Б", "Павел", "Новиков" },
                    { 10, "9В", "София", "Васильева" },
                    { 11, "7А", "Артем", "Соколов" },
                    { 12, "10В", "Виктория", "Павлова" },
                    { 13, "8Б", "Максим", "Семенов" },
                    { 14, "11В", "Алина", "Голубева" },
                    { 15, "9Г", "Никита", "Виноградов" }
                });

            migrationBuilder.InsertData(
                table: "Movements",
                columns: new[] { "Id", "BookId", "IssueDate", "ReturnDate", "StudentId" },
                values: new object[,]
                {
                    { 4, 3, new DateTime(2026, 4, 29, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 6 },
                    { 5, 7, new DateTime(2026, 4, 27, 10, 30, 0, 0, DateTimeKind.Unspecified), null, 7 },
                    { 6, 1, new DateTime(2026, 4, 26, 11, 0, 0, 0, DateTimeKind.Unspecified), null, 8 },
                    { 7, 8, new DateTime(2026, 4, 30, 15, 45, 0, 0, DateTimeKind.Unspecified), null, 9 },
                    { 8, 15, new DateTime(2026, 5, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), null, 10 },
                    { 9, 4, new DateTime(2026, 5, 2, 13, 20, 0, 0, DateTimeKind.Unspecified), null, 11 },
                    { 10, 10, new DateTime(2026, 5, 3, 10, 10, 0, 0, DateTimeKind.Unspecified), null, 12 },
                    { 11, 1, new DateTime(2026, 4, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 25, 18, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 14, 11, new DateTime(2026, 4, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 29, 15, 30, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 15, 14, new DateTime(2026, 4, 23, 13, 45, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 1, 14, 20, 0, 0, DateTimeKind.Unspecified), 14 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Status",
                value: 0);
        }
    }
}
