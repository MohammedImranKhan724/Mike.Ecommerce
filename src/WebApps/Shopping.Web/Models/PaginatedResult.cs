namespace Shopping.Web.Models;

public class PaginatedResult<T>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public long Count { get; set; }
    public List<T> Data { get; set; } = [];
}
