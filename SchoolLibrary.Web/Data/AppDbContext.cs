using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // === DbSet'ы для всех сущностей ===
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Movement> Movements => Set<Movement>();
    public DbSet<BookGenre> BookGenres => Set<BookGenre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Настройка связи N:N между Book и Genre через промежуточную сущность BookGenre ---
        modelBuilder.Entity<BookGenre>()
            .HasKey(bg => new { bg.BookId, bg.GenreId });

        modelBuilder.Entity<BookGenre>()
            .HasOne(bg => bg.Book)
            .WithMany(b => b.BookGenres)
            .HasForeignKey(bg => bg.BookId);

        modelBuilder.Entity<BookGenre>()
            .HasOne(bg => bg.Genre)
            .WithMany(g => g.BookGenres)
            .HasForeignKey(bg => bg.GenreId);

        // --- Seed Data: Жанры ---
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Фантастика" },
            new Genre { Id = 2, Name = "Классика" },
            new Genre { Id = 3, Name = "Учебная литература" },
            new Genre { Id = 4, Name = "Детектив" },
            new Genre { Id = 5, Name = "Приключения" }
        );

        // --- Seed Data: Ученики ---
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FirstName = "Иван", LastName = "Петров", ClassNumber = "9А" },
            new Student { Id = 2, FirstName = "Мария", LastName = "Сидорова", ClassNumber = "10Б" },
            new Student { Id = 3, FirstName = "Алексей", LastName = "Смирнов", ClassNumber = "8В" },
            new Student { Id = 4, FirstName = "Елена", LastName = "Кузнецова", ClassNumber = "11А" },
            new Student { Id = 5, FirstName = "Дмитрий", LastName = "Волков", ClassNumber = "7Г" },
            new Student { Id = 6, FirstName = "Анна", LastName = "Морозова", ClassNumber = "9Б" },
            new Student { Id = 7, FirstName = "Сергей", LastName = "Козлов", ClassNumber = "10А" },
            new Student { Id = 8, FirstName = "Ольга", LastName = "Лебедева", ClassNumber = "8А" },
            new Student { Id = 9, FirstName = "Павел", LastName = "Новиков", ClassNumber = "11Б" },
            new Student { Id = 10, FirstName = "София", LastName = "Васильева", ClassNumber = "9В" },
            new Student { Id = 11, FirstName = "Артем", LastName = "Соколов", ClassNumber = "7А" },
            new Student { Id = 12, FirstName = "Виктория", LastName = "Павлова", ClassNumber = "10В" },
            new Student { Id = 13, FirstName = "Максим", LastName = "Семенов", ClassNumber = "8Б" },
            new Student { Id = 14, FirstName = "Алина", LastName = "Голубева", ClassNumber = "11В" },
            new Student { Id = 15, FirstName = "Никита", LastName = "Виноградов", ClassNumber = "9Г" }
        );

        // --- Seed Data: Книги (25 штук) ---
        var books = new List<Book>
        {
            // Фантастика
            new Book { Id = 1, Title = "Дюна", Author = "Фрэнк Герберт", ISBN = "978-5-17-090000-1", YearPublished = 1965, Status = BookStatus.Available },
            new Book { Id = 2, Title = "Основание", Author = "Айзек Азимов", ISBN = "978-5-17-090000-2", YearPublished = 1951, Status = BookStatus.Issued },
            new Book { Id = 3, Title = "Нейромант", Author = "Уильям Гибсон", ISBN = "978-5-17-090000-3", YearPublished = 1984, Status = BookStatus.Issued },
            new Book { Id = 4, Title = "Марсианин", Author = "Энди Вейер", ISBN = "978-5-17-090000-4", YearPublished = 2011, Status = BookStatus.Issued },
            new Book { Id = 5, Title = "Задача трех тел", Author = "Лю Цысинь", ISBN = "978-5-17-090000-5", YearPublished = 2008, Status = BookStatus.Available },

            // Классика
            new Book { Id = 6, Title = "Преступление и наказание", Author = "Ф.М. Достоевский", ISBN = "978-5-17-090000-6", YearPublished = 1866, Status = BookStatus.Issued },
            new Book { Id = 7, Title = "Война и мир", Author = "Л.Н. Толстой", ISBN = "978-5-17-090000-7", YearPublished = 1869, Status = BookStatus.Issued },
            new Book { Id = 8, Title = "Мастер и Маргарита", Author = "М.А. Булгаков", ISBN = "978-5-17-090000-8", YearPublished = 1967, Status = BookStatus.Issued },
            new Book { Id = 9, Title = "Евгений Онегин", Author = "А.С. Пушкин", ISBN = "978-5-17-090000-9", YearPublished = 1833, Status = BookStatus.Available },
            new Book { Id = 10, Title = "Герой нашего времени", Author = "М.Ю. Лермонтов", ISBN = "978-5-17-090001-0", YearPublished = 1840, Status = BookStatus.Issued },

            // Учебная литература
            new Book { Id = 11, Title = "Алгебра 9 класс", Author = "Макарычев Ю.Н.", ISBN = "978-5-17-090001-1", YearPublished = 2020, Status = BookStatus.Available },
            new Book { Id = 12, Title = "Геометрия 10-11 класс", Author = "Атанасян Л.С.", ISBN = "978-5-17-090001-2", YearPublished = 2019, Status = BookStatus.Issued },
            new Book { Id = 13, Title = "Физика 8 класс", Author = "Перышкин А.В.", ISBN = "978-5-17-090001-3", YearPublished = 2021, Status = BookStatus.Available },
            new Book { Id = 14, Title = "Химия 9 класс", Author = "Рудзитис Г.Е.", ISBN = "978-5-17-090001-4", YearPublished = 2020, Status = BookStatus.Available },
            new Book { Id = 15, Title = "Биология 6 класс", Author = "Пасечник В.В.", ISBN = "978-5-17-090001-5", YearPublished = 2022, Status = BookStatus.Issued },

            // Детективы
            new Book { Id = 16, Title = "Шерлок Холмс", Author = "Артур Конан Дойл", ISBN = "978-5-17-090001-6", YearPublished = 1892, Status = BookStatus.Available },
            new Book { Id = 17, Title = "Десять негритят", Author = "Агата Кристи", ISBN = "978-5-17-090001-7", YearPublished = 1939, Status = BookStatus.Available },
            new Book { Id = 18, Title = "Убийство в Восточном экспрессе", Author = "Агата Кристи", ISBN = "978-5-17-090001-8", YearPublished = 1934, Status = BookStatus.Available },
            new Book { Id = 19, Title = "Дама с собачкой", Author = "Чехов А.П.", ISBN = "978-5-17-090001-9", YearPublished = 1899, Status = BookStatus.Available },
            new Book { Id = 20, Title = "Собака Баскервилей", Author = "Артур Конан Дойл", ISBN = "978-5-17-090002-0", YearPublished = 1902, Status = BookStatus.Available },

            // Приключения
            new Book { Id = 21, Title = "Остров сокровищ", Author = "Р.Л. Стивенсон", ISBN = "978-5-17-090002-1", YearPublished = 1883, Status = BookStatus.Available },
            new Book { Id = 22, Title = "Дети капитана Гранта", Author = "Жюль Верн", ISBN = "978-5-17-090002-2", YearPublished = 1868, Status = BookStatus.Available },
            new Book { Id = 23, Title = "Таинственный остров", Author = "Жюль Верн", ISBN = "978-5-17-090002-3", YearPublished = 1874, Status = BookStatus.Available },
            new Book { Id = 24, Title = "Робинзон Крузо", Author = "Даниэль Дефо", ISBN = "978-5-17-090002-4", YearPublished = 1719, Status = BookStatus.Available },
            new Book { Id = 25, Title = "Приключения Тома Сойера", Author = "Марк Твен", ISBN = "978-5-17-090002-5", YearPublished = 1876, Status = BookStatus.Available }
        };
        modelBuilder.Entity<Book>().HasData(books);

        // --- Seed Data: Связи Книги-Жанры (N:N) ---
        var bookGenres = new List<BookGenre>
        {

            new BookGenre { BookId = 1, GenreId = 1 }, // Дюна - Фантастика
            new BookGenre { BookId = 2, GenreId = 1 }, // Основание - Фантастика
            new BookGenre { BookId = 3, GenreId = 1 }, // Нейромант - Фантастика
            new BookGenre { BookId = 6, GenreId = 2 }, // Преступление... - Классика
            new BookGenre { BookId = 7, GenreId = 2 }, // Война и мир - Классика
            new BookGenre { BookId = 11, GenreId = 3 }, // Алгебра - Учебная
            new BookGenre { BookId = 16, GenreId = 4 }, // Шерлок - Детектив
            new BookGenre { BookId = 21, GenreId = 5 }, // Остров сокровищ - Приключения
        };
        modelBuilder.Entity<BookGenre>().HasData(bookGenres);


        // --- Seed Data: Выданные книги (Movements) ---
        modelBuilder.Entity<Movement>().HasData(
            // Активные выдачи (без возврата)
            new Movement { Id = 1, BookId = 2, StudentId = 1, IssueDate = new DateTime(2026, 4, 20, 10, 0, 0), ReturnDate = null },
            new Movement { Id = 2, BookId = 6, StudentId = 2, IssueDate = new DateTime(2026, 4, 25, 12, 30, 0), ReturnDate = null },
            new Movement { Id = 3, BookId = 12, StudentId = 3, IssueDate = new DateTime(2026, 4, 28, 9, 15, 0), ReturnDate = null },
            new Movement { Id = 4, BookId = 3, StudentId = 6, IssueDate = new DateTime(2026, 4, 29, 14, 0, 0), ReturnDate = null },
            new Movement { Id = 5, BookId = 7, StudentId = 7, IssueDate = new DateTime(2026, 4, 27, 10, 30, 0), ReturnDate = null },
            new Movement { Id = 6, BookId = 1, StudentId = 8, IssueDate = new DateTime(2026, 4, 26, 11, 0, 0), ReturnDate = null },
            new Movement { Id = 7, BookId = 8, StudentId = 9, IssueDate = new DateTime(2026, 4, 30, 15, 45, 0), ReturnDate = null },
            new Movement { Id = 8, BookId = 15, StudentId = 10, IssueDate = new DateTime(2026, 5, 1, 9, 0, 0), ReturnDate = null },
            new Movement { Id = 9, BookId = 4, StudentId = 11, IssueDate = new DateTime(2026, 5, 2, 13, 20, 0), ReturnDate = null },
            new Movement { Id = 10, BookId = 10, StudentId = 12, IssueDate = new DateTime(2026, 5, 3, 10, 10, 0), ReturnDate = null },
            // Завершенные выдачи (с возвратом)
            new Movement { Id = 11, BookId = 1, StudentId = 8, IssueDate = new DateTime(2026, 4, 20, 9, 0, 0), ReturnDate = new DateTime(2026, 4, 25, 18, 0, 0) },
            new Movement { Id = 12, BookId = 5, StudentId = 4, IssueDate = new DateTime(2026, 4, 15, 14, 30, 0), ReturnDate = new DateTime(2026, 4, 22, 16, 45, 0) },
            new Movement { Id = 13, BookId = 9, StudentId = 5, IssueDate = new DateTime(2026, 4, 18, 11, 15, 0), ReturnDate = new DateTime(2026, 4, 28, 12, 0, 0) },
            new Movement { Id = 14, BookId = 11, StudentId = 13, IssueDate = new DateTime(2026, 4, 21, 10, 0, 0), ReturnDate = new DateTime(2026, 4, 29, 15, 30, 0) },
            new Movement { Id = 15, BookId = 14, StudentId = 14, IssueDate = new DateTime(2026, 4, 23, 13, 45, 0), ReturnDate = new DateTime(2026, 5, 1, 14, 20, 0) }
        );
    }
}