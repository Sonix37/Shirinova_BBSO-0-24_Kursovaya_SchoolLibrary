using SchoolLibrary.Web.Models;
using SchoolLibrary.Web.Models.Dtos;
namespace SchoolLibrary.Web.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooksAsync();
    Task AddBookAsync(Book book);
    Task IssueBookAsync(int bookId, int studentId);
    Task<List<BookWithCurrentHolderDto>> GetAllBooksWithHoldersAsync();
    Task ReturnBookAsync(int movementId);
    Task<Book?> GetBookByIdAsync(int id);
    Task<List<Movement>> GetActiveMovementsAsync();
    Task<List<Movement>> GetCompletedMovementsAsync();
}