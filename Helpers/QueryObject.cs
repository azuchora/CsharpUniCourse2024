using testowy.Enums;

namespace testowy.Helpers
{
    public class QueryObject
    {
        public string? Name { get; set; } = null;
        public string? CompanyName { get; set; } = null;
        public string? SortBy { get; set; } = null;
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
