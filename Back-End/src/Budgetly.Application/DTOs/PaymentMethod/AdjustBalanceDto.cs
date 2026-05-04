namespace Budgetly.Application.DTOs.PaymentMethod
{
    public class AdjustBalanceDto
    {
        public decimal NewBalance { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
