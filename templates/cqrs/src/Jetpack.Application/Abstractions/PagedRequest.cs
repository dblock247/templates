namespace Jetpack.Application.Abstractions;

public abstract class PagedRequest
{
    /// <summary>
    /// The number of records to return on a page.
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// The current page number.  Note: this is 1 based.
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// An optional sort column to be applied to the result set.
    /// </summary>
    public string SortColumn { get; set; } = null!;

    /// <summary>
    /// a boolean indicating if the sort is ascending.
    /// </summary>
    public bool SortAscending { get; set; } = true;

    public int TotalRows { get; protected set; }
}
