using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Web.Data;
using SchoolLibrary.Web.Models;
using SchoolLibrary.Web.Models.Dtos;
using FluentValidation;

namespace SchoolLibrary.Web.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly IValidator<Book> _validator;


    public BookService(AppDbContext context, IValidator<Book> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _context.Books
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .ToListAsync();
    }

    public async Task AddBookAsync(Book book)
    {
        // 3. ПРОВЕРЯЕМ ПРАВИЛА ПЕРЕД СОХРАНЕНИЕМ
        var validationResult = await _validator.ValidateAsync(book);

        if (!validationResult.IsValid)
        {
            // Если есть ошибки, собираем их в одну строку
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            // И выбрасываем исключение, которое поймает интерфейс
            throw new ValidationException(errors);
        }

        // 4. Сохраняем только если всё ОК
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
    }

    public async Task IssueBookAsync(int bookId, int studentId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null || book.Status != BookStatus.Available)
            throw new InvalidOperationException("Книга недоступна для выдачи");

        book.Status = BookStatus.Issued;

        var movement = new Movement
        {
            BookId = bookId,
            StudentId = studentId,
            IssueDate = DateTime.UtcNow
        };

        _context.Movements.Add(movement);
        await _context.SaveChangesAsync();
    }

    public async Task ReturnBookAsync(int movementId)
    {
        var movement = await _context.Movements
            .Include(m => m.Book)
            .FirstOrDefaultAsync(m => m.Id == movementId && m.ReturnDate == null);

        if (movement == null) throw new InvalidOperationException("Запись не найдена");

        movement.ReturnDate = DateTime.UtcNow;
        movement.Book!.Status = BookStatus.Available;
        await _context.SaveChangesAsync();
    }
    public async Task<List<BookWithCurrentHolderDto>> GetAllBooksWithHoldersAsync()
    {
        var books = await _context.Books
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .Include(b => b.Movements)
                .ThenInclude(m => m.Student)
            .ToListAsync();

        return books.Select(book =>
        {
            // Находим последнюю активную выдачу (без ReturnDate)
            var activeMovement = book.Movements
                .Where(m => m.ReturnDate == null)
                .OrderByDescending(m => m.IssueDate)
                .FirstOrDefault();

            return new BookWithCurrentHolderDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                YearPublished = book.YearPublished,
                Status = book.Status,
                BookGenres = book.BookGenres,
                CurrentHolderName = activeMovement?.Student != null
                    ? $"{activeMovement.Student.LastName} {activeMovement.Student.FirstName}"
                    : null,
                CurrentHolderClass = activeMovement?.Student?.ClassNumber,
                IssueDate = activeMovement?.IssueDate
            };
        }).ToList();
    }
    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _context.Books
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .Include(b => b.Movements).ThenInclude(m => m.Student)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
    public async Task<List<Movement>> GetActiveMovementsAsync()
    {
        return await _context.Movements
            .Include(m => m.Book)
            .Include(m => m.Student)
            .Where(m => m.ReturnDate == null)
            .OrderByDescending(m => m.IssueDate)
            .ToListAsync();
    }

    public async Task<List<Movement>> GetCompletedMovementsAsync()
    {
        return await _context.Movements
            .Include(m => m.Book)
            .Include(m => m.Student)
            .Where(m => m.ReturnDate != null)
            .OrderByDescending(m => m.ReturnDate)
            .Take(50) // Последние 50 возвратов
            .ToListAsync();
    }
}