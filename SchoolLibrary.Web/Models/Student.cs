using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.Web.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Фамилия обязательна")]
    [StringLength(50, ErrorMessage = "Фамилия не может быть длиннее 50 символов")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Имя обязательно")]
    [StringLength(50, ErrorMessage = "Имя не может быть длиннее 50 символов")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Класс обязателен")]
    [RegularExpression(@"^[0-9]{1,2}[А-Яа-я]$", ErrorMessage = "Неверный формат класса (пример: 9А, 10Б)")]
    public string ClassNumber { get; set; } = string.Empty;

    public ICollection<Movement> Movements { get; set; } = new List<Movement>();
}