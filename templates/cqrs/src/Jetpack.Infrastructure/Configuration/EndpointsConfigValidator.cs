using FluentValidation;
using Jetpack.Domain.Configuration;

namespace Jetpack.Infrastructure.Configuration;

internal class EndpointsConfigValidator : AbstractValidator<EndpointsConfig>
{
    public EndpointsConfigValidator()
    {

    }
}
