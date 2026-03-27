namespace Budgetly.Infrastructure.Persistence.Configurations
{
    public class InvestmentConfiguration : IEntityTypeConfiguration<Investment>
    {
        public void Configure(EntityTypeBuilder<Investment> builder)
        {
            builder.ToTable("Investments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.BuyDate)
                   .IsRequired();

            builder.Property(   x => x.Notes)
                   .HasMaxLength(500);

            builder.Property(x => x.Quantity)
                .HasColumnType("decimal(18,4)");

            builder.Property(x => x.BuyPricePerUnit)
                .HasColumnType("decimal(18,2)");

            builder.HasOne<ApplicationUser>()
                   .WithMany(i => i.Investments)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
