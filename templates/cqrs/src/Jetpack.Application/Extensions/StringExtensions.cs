using System;
using System.Text.RegularExpressions;

namespace Jetpack.Application.Extensions;

public static class StringExtensions
{
    extension(string? value)
    {
        public bool IsNotEmpty => !string.IsNullOrWhiteSpace(value);
        public bool IsEmpty => string.IsNullOrWhiteSpace(value);
        public string? SanitizedPhone {
            get
            {
                if (value.IsNotEmpty)
                    return null;

                if (value!.StartsWith("1"))
                    value = value[1..];

                value = Regex.Replace(value, "[^0-9]", string.Empty);
                return value.IsNotEmpty ? value : null;
            }
        }

        public T? ToEnum<T>() where T : struct, Enum
        {
            if (Enum.TryParse(typeof(T), value, true, out var result))
                return (T)result;

            return null;
        }
    }
}
