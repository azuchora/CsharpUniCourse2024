using System.ComponentModel.DataAnnotations;

namespace testowy.Dtos.Stock
{
    public class UpdateStockDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Name must be at least 1 character")]
        [MaxLength(20, ErrorMessage = "Name cannot be over 20 characters")]
        public required string Name { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "CompanyName must be at least 1 character")]
        [MaxLength(50, ErrorMessage = "CompanyName cannot be over 20 characters")]
        public required string CompanyName { get; set; }

        [Required]
        [Range(1, 100000000)]
        public decimal Purchase { get; set; }

        [Required]
        [Range(0.001, 100)]
        public decimal LastDiv { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Industry must be at least 1 character")]
        [MaxLength(50, ErrorMessage = "Industry cannot be over 50 characters")]
        public required string Industry { get; set; }

        [Required]
        [Range(1, 10000000)]
        public long MarketCap { get; set; }
    }
}
