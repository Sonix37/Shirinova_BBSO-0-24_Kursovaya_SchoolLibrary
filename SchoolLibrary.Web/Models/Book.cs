namespace SchoolLibrary.Web.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int YearPublished { get; set; }
    public BookStatus Status { get; set; } = BookStatus.Available;

    // Связь N:N с жанрами
    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();

    // История перемещений
    public ICollection<Movement> Movements { get; set; } = new List<Movement>();
}

public enum BookStatus
{
    Available,
    Issued,
    Lost,
    Repair
}