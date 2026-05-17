using FluentValidation;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Models.Validators
{
    public class BookValidator : AbstractValidator<Book>
    {
        public BookValidator()
        {
            Console.WriteLine("=== BookValidator СОЗДАН ===");
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Название книги обязательно")
                .MaximumLength(200).WithMessage("Название не должно превышать 200 символов");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("Автор обязателен")
                .MaximumLength(100).WithMessage("Имя автора не должно превышать 100 символов");

            RuleFor(x => x.ISBN)
                .NotEmpty().WithMessage("ISBN обязателен");

            RuleFor(x => x.YearPublished)
                .NotEmpty().WithMessage("Год издания обязателен")
                .InclusiveBetween(0, 2026).WithMessage("Год издания должен быть между 0 и 2026");
        }
    }
}