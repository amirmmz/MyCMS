using FluentValidation;
using MyCms.Application.Orders;

namespace MyCms.Application.Validation;

public class CheckoutDtoValidator : AbstractValidator<CheckoutDto>
{
    public CheckoutDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.City).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Line1).NotEmpty().MaximumLength(256);
        RuleFor(x => x.PostalCode).MaximumLength(20).When(x => !string.IsNullOrWhiteSpace(x.PostalCode));

        RuleFor(x => x.Items).NotEmpty().WithMessage("سبد خرید خالی است.");
        RuleForEach(x => x.Items).ChildRules(i =>
        {
            i.RuleFor(c => c.ProductId).NotEmpty();
            i.RuleFor(c => c.Quantity).GreaterThan(0);
        });
    }
}
