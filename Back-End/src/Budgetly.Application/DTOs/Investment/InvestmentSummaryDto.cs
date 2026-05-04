namespace Budgetly.Application.DTOs.Investment
{
    public class InvestmentSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public InvestmentType Type { get; set; }
        public decimal TotalCurrentValue { get; set; }
        public decimal ProfitLoss { get; set; }
        public string DisplayName => $"{Name} - {TotalCurrentValue:C}";
    }
}
