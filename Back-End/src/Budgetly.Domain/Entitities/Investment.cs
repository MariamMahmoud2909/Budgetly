namespace Budgetly.Domain.Entitities
{
    public class Investment : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Notes { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public InvestmentType Type { get; set; }
        public InvestmentUnit Unit { get; set; }
        public decimal CurrentPricePerUnit { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
