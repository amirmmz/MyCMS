using FluentValidation;
using MyCms.Application.Posts;

namespace MyCms.Application.Validation;

public class PostUpsertDtoValidator : AbstractValidator<PostUpsertDto>
{
    public PostUpsertDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(160)
            .Matches("^[a-z0-9-]+$");
        RuleFor(x => x.Type).NotEmpty();
    }
}
