namespace Budgetly.Domain.Entitities
{
    public class Investment : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public decimal Quantity { get; set; }
        public InvestmentType Type { get; set; }
        public InvestmentUnit Unit { get; set; }
        public decimal CurrentPricePerUnit { get; set; }
        public decimal BuyPricePerUnit { get; set; }
        public DateTime BuyDate { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
