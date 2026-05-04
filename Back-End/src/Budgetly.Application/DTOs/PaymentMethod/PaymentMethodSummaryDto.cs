namespace Budgetly.Application.DTOs.PaymentMethod
{
    public class PaymentMethodSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PaymentMethodType Type { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName => $"{Name} ({Type}) - {Balance:C}";
    }
}
