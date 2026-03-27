using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Reflection;

namespace Budgetly.Infrastructure.Persistence
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Investment> Investments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<SavingGoal> SavingGoals { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
