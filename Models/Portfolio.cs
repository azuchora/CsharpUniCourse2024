using System.ComponentModel.DataAnnotations.Schema;
using testowy.Model;

namespace testowy.Models
{
    [Table("Portfolios")]
    public class Portfolio
    {
        public required string UserId { get; set; }
        public required int StockId { get; set; }
        public required User User { get; set; }
        public required Stock Stock { get; set; }
    }
}
