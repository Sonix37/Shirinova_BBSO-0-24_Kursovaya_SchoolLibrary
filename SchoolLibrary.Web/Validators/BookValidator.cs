using FluentValidation;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Models;

public class BookValidator : AbstractValidator<Book>
{
    public BookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Название книги обязательно");
        RuleFor(x => x.Author).NotEmpty().WithMessage("Автор обязателен");
        RuleFor(x => x.ISBN).NotEmpty().WithMessage("ISBN обязателен");
        RuleFor(x => x.YearPublished).GreaterThan(0).WithMessage("Год издания должен быть положительным");
    }
}