using System;
using System.Linq;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Jetpack.Application.Extensions;

public static class OptionsBuilderFluentValidationExtension
{
    extension<T>(OptionsBuilder<T> builder) where T : class
    {
        public OptionsBuilder<T> ValidateFluently()
        {
            builder.Services.AddSingleton(
                x => new FluentValidationOptions<T>(builder.Name, x.GetRequiredService<IValidator<T>>()));
            return builder;
        }
    }
}

/// <summary>
///
/// </summary>
/// <typeparam name="T"></typeparam>
/// <see href="https://www.youtube.com/watch?v=jblRYDMTtvg"/>
public class FluentValidationOptions<T> : IValidateOptions<T> where T : class
{
    public string? Name { get; set; }
    private readonly IValidator<T> _validator;

    public FluentValidationOptions(string? name, IValidator<T> validator)
    {
        Name = name;
        _validator = validator;
    }

    public ValidateOptionsResult Validate(string? name, T options)
    {
        if (name != null && Name != name)
        {
            return ValidateOptionsResult.Skip;
        }

        ArgumentNullException.ThrowIfNull(options);

        var result = _validator.Validate(options);
        if (result.IsValid)
            return ValidateOptionsResult.Success;

        var errors = result.Errors
            .Select(x => $"Options validate failed for '{x.PropertyName}' with error: '{x.ErrorMessage}'.");

        return ValidateOptionsResult.Fail(errors);
    }
}
