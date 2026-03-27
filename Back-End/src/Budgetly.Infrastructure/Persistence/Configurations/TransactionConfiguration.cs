namespace Budgetly.Infrastructure.Persistence.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(t => t.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.TransactionDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne<ApplicationUser>()
                   .WithMany(t => t.Transactions)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.PaymentMethod)
                   .WithMany(p => p.Transactions)
                   .HasForeignKey(t => t.PaymentMethodId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.ToPaymentMethod)
                   .WithMany()
                   .HasForeignKey(t => t.ToPaymentMethodId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Category)
                   .WithMany(c => c.Transactions)
                   .HasForeignKey(t => t.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}