namespace Budgetly.Application.DTOs.PaymentMethod
{
    public class PaymentMethodSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PaymentMethodType Type { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }

        // For dropdowns and quick displays
        public string DisplayName => $"{Name} ({Type})";
        public string BalanceDisplay => Balance.ToString("C");

        // For transaction forms - shows if method is usable
        public bool CanUseForTransactions => IsActive;
    }
}
