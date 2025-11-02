using FluentValidation;
using MyCms.Application.Categories;

namespace MyCms.Application.Validation;

public class CategoryUpsertDtoValidator : AbstractValidator<CategoryUpsertDto>
{
    public CategoryUpsertDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(160)
            .Matches("^[a-z0-9-]+$").WithMessage("اسلاگ فقط حروف کوچک، عدد و خط‌تیره.");
    }
}
