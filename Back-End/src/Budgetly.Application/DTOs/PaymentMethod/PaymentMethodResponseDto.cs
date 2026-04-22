namespace Budgetly.Application.DTOs.PaymentMethod
{
    public class PaymentMethodResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PaymentMethodType Type { get; set; }
        public decimal Balance { get; set; }
        public decimal? CreditLimit { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Helper properties
        public decimal AvailableCredit => CreditLimit.HasValue ? CreditLimit.Value - Balance : 0;
        public bool IsOverLimit => CreditLimit.HasValue && Balance > CreditLimit.Value;
    }
}
