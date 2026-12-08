using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs.Stock
{
    public class CreateStockRequestDto
    {
        [Required, MaxLength(10), MinLength(2)]
        public string Symbol { get; set; } = string.Empty;
        [Required, MaxLength(100), MinLength(2)]
        public string CompanyName { get; set; } = string.Empty;
        [Required, Range(0, 1000000000)]
        public decimal Purchase { get; set; }
        [Required, Range(0.0001, 1000000000)]
        public decimal LastDiv { get; set; }
        [Required, MaxLength(100), MinLength(2)]
        public string Industry { get; set; } = string.Empty;
        
        [Required, Range(0, 1000000000)]
        public long MarketCap { get; set; }
    }
}
