namespace testowy.Dtos.Comment
{
    public class CommentDto
    {
        public int Id { get; set; }

        public required string Title { get; set; }

        public required string Content { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int? StockId { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
    }
}
