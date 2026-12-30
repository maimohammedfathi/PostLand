using FluentValidation;

namespace PostLandApplication.Features.Posts.Commands.UpdatePost
{
    public class UpdateCommandValidator : AbstractValidator<UpdatePostCommand>
    {
        public UpdateCommandValidator()
        {
            RuleFor(p => p.Title)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(p => p.Content)
                .NotEmpty();
        }
    }
}
