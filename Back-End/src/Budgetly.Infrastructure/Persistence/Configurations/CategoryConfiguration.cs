namespace Budgetly.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).
                IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Color)
                .IsRequired()
                .HasMaxLength(7); //HexColor

            builder.Property(x => x.Icon)
                   .HasMaxLength(2048);

            builder.Property(x => x.IsDefault)
                .HasDefaultValue(false);

            builder.HasOne<ApplicationUser>()
                   .WithMany(c => c.Categories)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
