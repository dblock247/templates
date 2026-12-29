using FluentValidation;
using Jetpack.Domain.Configuration;

namespace Jetpack.Infrastructure.Configuration;

internal class SsoConfigValidator : AbstractValidator<SsoConfig>
{
    public SsoConfigValidator()
    {
        RuleFor(x => x.Authority).NotEmpty();
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.ClientSecret).NotEmpty();
        RuleFor(x => x.IgnoreSslErrors).NotEmpty();
    }
}
