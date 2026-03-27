namespace Budgetly.Infrastructure.Persistence.Configurations
{
    public class SavingGoalConfiguration : IEntityTypeConfiguration<SavingGoal>
    {
        public void Configure(EntityTypeBuilder<SavingGoal> builder)
        {
            builder.ToTable("SavingGoals");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.TargetAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.CurrentAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.StartDate)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(x => x.IsCompleted)
                .HasDefaultValue (false);

            builder.HasOne<ApplicationUser>()
                   .WithMany(s => s.SavingGoals)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Category)
                   .WithMany(c => c.SavingGoals)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
