using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchoolLibrary.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "ISBN", "Status", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "Фрэнк Герберт", "978-5-17-090000-1", 0, "Дюна", 1965 },
                    { 2, "Айзек Азимов", "978-5-17-090000-2", 1, "Основание", 1951 },
                    { 3, "Уильям Гибсон", "978-5-17-090000-3", 0, "Нейромант", 1984 },
                    { 4, "Энди Вейер", "978-5-17-090000-4", 0, "Марсианин", 2011 },
                    { 5, "Лю Цысинь", "978-5-17-090000-5", 0, "Задача трех тел", 2008 },
                    { 6, "Ф.М. Достоевский", "978-5-17-090000-6", 1, "Преступление и наказание", 1866 },
                    { 7, "Л.Н. Толстой", "978-5-17-090000-7", 0, "Война и мир", 1869 },
                    { 8, "М.А. Булгаков", "978-5-17-090000-8", 0, "Мастер и Маргарита", 1967 },
                    { 9, "А.С. Пушкин", "978-5-17-090000-9", 0, "Евгений Онегин", 1833 },
                    { 10, "М.Ю. Лермонтов", "978-5-17-090001-0", 0, "Герой нашего времени", 1840 },
                    { 11, "Макарычев Ю.Н.", "978-5-17-090001-1", 0, "Алгебра 9 класс", 2020 },
                    { 12, "Атанасян Л.С.", "978-5-17-090001-2", 1, "Геометрия 10-11 класс", 2019 },
                    { 13, "Перышкин А.В.", "978-5-17-090001-3", 0, "Физика 8 класс", 2021 },
                    { 14, "Рудзитис Г.Е.", "978-5-17-090001-4", 0, "Химия 9 класс", 2020 },
                    { 15, "Пасечник В.В.", "978-5-17-090001-5", 0, "Биология 6 класс", 2022 },
                    { 16, "Артур Конан Дойл", "978-5-17-090001-6", 0, "Шерлок Холмс", 1892 },
                    { 17, "Агата Кристи", "978-5-17-090001-7", 0, "Десять негритят", 1939 },
                    { 18, "Агата Кристи", "978-5-17-090001-8", 0, "Убийство в Восточном экспрессе", 1934 },
                    { 19, "Чехов А.П.", "978-5-17-090001-9", 0, "Дама с собачкой", 1899 },
                    { 20, "Артур Конан Дойл", "978-5-17-090002-0", 0, "Собака Баскервилей", 1902 },
                    { 21, "Р.Л. Стивенсон", "978-5-17-090002-1", 0, "Остров сокровищ", 1883 },
                    { 22, "Жюль Верн", "978-5-17-090002-2", 0, "Дети капитана Гранта", 1868 },
                    { 23, "Жюль Верн", "978-5-17-090002-3", 0, "Таинственный остров", 1874 },
                    { 24, "Даниэль Дефо", "978-5-17-090002-4", 0, "Робинзон Крузо", 1719 },
                    { 25, "Марк Твен", "978-5-17-090002-5", 0, "Приключения Тома Сойера", 1876 }
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 4, "Детектив" },
                    { 5, "Приключения" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "ClassNumber", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "9А", "Иван", "Петров" },
                    { 2, "10Б", "Мария", "Сидорова" },
                    { 3, "8В", "Алексей", "Смирнов" },
                    { 4, "11А", "Елена", "Кузнецова" },
                    { 5, "7Г", "Дмитрий", "Волков" }
                });

            migrationBuilder.InsertData(
                table: "BookGenres",
                columns: new[] { "BookId", "GenreId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 6, 2 },
                    { 7, 2 },
                    { 11, 3 },
                    { 16, 4 },
                    { 21, 5 }
                });

            migrationBuilder.InsertData(
                table: "Movements",
                columns: new[] { "Id", "BookId", "IssueDate", "ReturnDate", "StudentId" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 4, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), null, 1 },
                    { 2, 6, new DateTime(2026, 4, 25, 12, 30, 0, 0, DateTimeKind.Unspecified), null, 2 },
                    { 3, 12, new DateTime(2026, 4, 28, 9, 15, 0, 0, DateTimeKind.Unspecified), null, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 7, 2 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 11, 3 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 16, 4 });

            migrationBuilder.DeleteData(
                table: "BookGenres",
                keyColumns: new[] { "BookId", "GenreId" },
                keyValues: new object[] { 21, 5 });

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Movements",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
