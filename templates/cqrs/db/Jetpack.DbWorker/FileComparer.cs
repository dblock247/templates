using System;
using System.Collections.Generic;

namespace Jetpack.DbWorker;

public class FileComparer : IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        var rc = string.Compare(x, y, StringComparison.CurrentCultureIgnoreCase);
        if (rc == 0)
        {
            return 0;
        }

        var alt = x!.Replace("DbUpdate", "DbWorker");
        return string.Compare(alt, y, StringComparison.CurrentCultureIgnoreCase);
    }
}
