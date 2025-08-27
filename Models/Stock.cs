using System.ComponentModel.DataAnnotations.Schema;
using testowy.Models;

namespace testowy.Model
{
    [Table("Stocks")]
    public class Stock
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string CompanyName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Purchase { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LastDiv { get; set; }

        public required string Industry { get; set; }

        public long MarketCap { get; set; }

        public List<Comment> Comments { get; set; } = new List<Comment>();
        public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
    }
}
