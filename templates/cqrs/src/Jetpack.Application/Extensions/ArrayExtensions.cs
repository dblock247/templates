using System;

namespace Jetpack.Application.Extensions;

public static class ArrayExtensions
{
    extension<T>(T[] array)
    {
        public int IndexOf(T value)
        {
            return Array.IndexOf(array, value);
        }
    }
}
