namespace WebApplication1.DTOs.Stock
{
    public class PatchUpdateStockDto
    {
        public string? Symbol { get; set; } = string.Empty;
        public string? CompanyName { get; set; } = string.Empty;
        public decimal Purchase { get; set; }

    }
}
