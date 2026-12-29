using System.Linq;
using System.Linq.Dynamic.Core;

namespace Jetpack.Application.Common;

public static class SortedResult
{
    extension<T>(IQueryable<T> collection)
    {
        public IQueryable<T> Sort(string sortBy, string fallbackSort, bool ascending = false)
        {
            return string.IsNullOrWhiteSpace(sortBy)
                ? collection.OrderBy(fallbackSort + (ascending ? string.Empty : " descending"))
                : collection.OrderBy(sortBy + (ascending ? string.Empty : " descending"));
        }
    }
}
