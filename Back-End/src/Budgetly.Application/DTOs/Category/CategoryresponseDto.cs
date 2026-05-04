namespace Budgetly.Application.DTOs.Category
{
    public class CategoryresponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }
}
