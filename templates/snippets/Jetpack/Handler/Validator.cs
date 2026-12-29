using FluentValidation;

namespace Jetpack.Handler;

public class Validator : AbstractValidator<JetpackRequest>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
