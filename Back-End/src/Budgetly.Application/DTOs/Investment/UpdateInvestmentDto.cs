namespace Budgetly.Application.DTOs.Investment
{
    public class UpdateInvestmentDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public decimal Quantity { get; set; }
        public InvestmentType Type { get; set; }
        public InvestmentUnit Unit { get; set; }
        public decimal CurrentPricePerUnit { get; set; }
    }
}
