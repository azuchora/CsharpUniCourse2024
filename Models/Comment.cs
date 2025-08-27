using System.ComponentModel.DataAnnotations.Schema;
using testowy.Model;

namespace testowy.Models
{
    [Table("Comments")]
    public class Comment
    {
        public int Id { get; set; }

        public required string Title { get; set; }

        public required string Content { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int? StockId { get; set; }
        
        public Stock? Stock { get; set; }

        public string? UserId { get; set; }

        public User? User { get; set; }
    }
}
