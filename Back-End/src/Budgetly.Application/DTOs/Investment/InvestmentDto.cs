namespace Budgetly.Application.DTOs.Investment
{
    public class InvestmentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public decimal Quantity { get; set; }
        public InvestmentType Type { get; set; }
        public InvestmentUnit Unit { get; set; }
        public decimal CurrentPricePerUnit { get; set; }
        public decimal BuyPricePerUnit { get; set; }
        public DateTime BuyDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal TotalBuyCost => Quantity * BuyPricePerUnit;
        public decimal TotalCurrentValue => Quantity * CurrentPricePerUnit;
        public decimal ProfitLoss => TotalCurrentValue - TotalBuyCost;
        public decimal ProfitLossPercentage => TotalBuyCost > 0 ? (ProfitLoss / TotalBuyCost) * 100 : 0;
        public string ProfitLossDisplay => ProfitLoss >= 0 ? $"+{ProfitLoss:C}" : $"{ProfitLoss:C}";
    }
}
