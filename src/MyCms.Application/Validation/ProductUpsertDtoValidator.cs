using FluentValidation;
using MyCms.Application.Products;

namespace MyCms.Application.Validation;

public class ProductUpsertDtoValidator : AbstractValidator<ProductUpsertDto>
{
    public ProductUpsertDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(160)
            .Matches("^[a-z0-9-]+$").WithMessage("اسلاگ فقط حروف کوچک، عدد و خط‌تیره.");
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ImageUrl)
            .Cascade(CascadeMode.Stop)
            .Must(u => string.IsNullOrWhiteSpace(u) || Uri.IsWellFormedUriString(u, UriKind.Absolute))
            .WithMessage("آدرس تصویر معتبر نیست.");
    }
}
