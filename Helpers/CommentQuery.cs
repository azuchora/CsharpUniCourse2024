using testowy.Enums;

namespace testowy.Helpers
{
    public class CommentQuery
    {
        public string Name { get; set; } = string.Empty;
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
    }
}
