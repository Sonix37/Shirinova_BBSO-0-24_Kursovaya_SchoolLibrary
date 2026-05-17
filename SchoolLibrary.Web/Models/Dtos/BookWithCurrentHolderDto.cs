namespace SchoolLibrary.Web.Models.Dtos;

public class BookWithCurrentHolderDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int YearPublished { get; set; }
    public BookStatus Status { get; set; }
    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();

    // Информация о текущем владельце (если книга выдана)
    public string? CurrentHolderName { get; set; } // "Фамилия Имя"
    public string? CurrentHolderClass { get; set; } // Класс
    public DateTime? IssueDate { get; set; } // Дата выдачи
}