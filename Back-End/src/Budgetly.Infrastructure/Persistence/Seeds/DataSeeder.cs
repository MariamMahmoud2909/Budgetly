namespace Budgetly.Infrastructure.Persistence.Seeds
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedDefaultCategoriesAsync(context);
            await SeedTestUserAsync(userManager, context);
        }

        // ─── Default Categories ────────────────────────────────────────────────
        private static async Task SeedDefaultCategoriesAsync(AppDbContext context)
        {
            if (await context.Categories.AnyAsync(c => c.IsDefault))
                return;

            var categories = new List<Category>
        {
            new() { Id = Guid.NewGuid(), Name = "Food & Dining",      Color = "#FF6B6B", Icon = "🍽️",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Transportation",     Color = "#4ECDC4", Icon = "🚗",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Shopping",           Color = "#45B7D1", Icon = "🛍️",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Housing & Rent",     Color = "#96CEB4", Icon = "🏠",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Healthcare",         Color = "#FFEAA7", Icon = "🏥",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Entertainment",      Color = "#DDA0DD", Icon = "🎬",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Education",          Color = "#98D8C8", Icon = "📚",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Salary",             Color = "#51CF66", Icon = "💰",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Freelance",          Color = "#74C0FC", Icon = "💻",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Investments",        Color = "#FFD43B", Icon = "📈",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Subscriptions",      Color = "#F783AC", Icon = "📱",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Utilities",          Color = "#A9E34B", Icon = "⚡",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Savings",            Color = "#63E6BE", Icon = "🏦",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Personal Care",      Color = "#FFA94D", Icon = "💆",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Gifts & Donations",  Color = "#CC5DE8", Icon = "🎁",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Travel",             Color = "#20C997", Icon = "✈️",  IsDefault = true, UserId = null },
            new() { Id = Guid.NewGuid(), Name = "Other",              Color = "#868E96", Icon = "📦",  IsDefault = true, UserId = null },
        };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        // ─── Test User + Sample Data ───────────────────────────────
        private static async Task SeedTestUserAsync(
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            const string testEmail = "test@budgetly.com";
            const string testPassword = "Test@1234";

            if (await userManager.FindByEmailAsync(testEmail) is not null)
                return;

            var user = new ApplicationUser
            {
                FirstName = "Test",
                LastName = "User",
                Email = testEmail,
                UserName = testEmail,
                PhoneNumber = "+201000000000",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, testPassword);
            if (!result.Succeeded) return;

            // ─── Payment Methods ───────────────────────────────────────────────
            var cash = new PaymentMethod
            {
                Id = Guid.NewGuid(),
                Name = "Cash",
                Type = PaymentMethodType.Cash,
                Balance = 5000m,
                IsActive = true,
                UserId = user.Id
            };

            var debitCard = new PaymentMethod
            {
                Id = Guid.NewGuid(),
                Name = "NBE Debit Card",
                Type = PaymentMethodType.DebitCard,
                Balance = 25000m,
                IsActive = true,
                UserId = user.Id
            };

            var creditCard = new PaymentMethod
            {
                Id = Guid.NewGuid(),
                Name = "HSBC Credit Card",
                Type = PaymentMethodType.CreditCard,
                Balance = 3500m,
                CreditLimit = 20000m,
                IsActive = true,
                UserId = user.Id
            };

            await context.PaymentMethods.AddRangeAsync(cash, debitCard, creditCard);
            await context.SaveChangesAsync();

            // ─── Get seeded default categories ────────────────────────────────
            var food = await context.Categories.FirstAsync(c => c.Name == "Food & Dining");
            var transport = await context.Categories.FirstAsync(c => c.Name == "Transportation");
            var shopping = await context.Categories.FirstAsync(c => c.Name == "Shopping");
            var salary = await context.Categories.FirstAsync(c => c.Name == "Salary");
            var entertainment = await context.Categories.FirstAsync(c => c.Name == "Entertainment");
            var subscriptions = await context.Categories.FirstAsync(c => c.Name == "Subscriptions");
            var savings = await context.Categories.FirstAsync(c => c.Name == "Savings");
            var investments = await context.Categories.FirstAsync(c => c.Name == "Investments");

            // ─── Transactions ──────────────────────────────────────────────────
            var transactions = new List<Transaction>
        {
            new() {
                Id = Guid.NewGuid(), Title = "Monthly Salary", Type = TransactionType.Income,
                Amount = 15000m, CategoryId = salary.Id, PaymentMethodId = debitCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-25), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Grocery Run", Type = TransactionType.Expense,
                Amount = 450m, CategoryId = food.Id, PaymentMethodId = cash.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-20), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Uber Ride", Type = TransactionType.Expense,
                Amount = 85m, CategoryId = transport.Id, PaymentMethodId = debitCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-18), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Cinema Ticket", Type = TransactionType.Expense,
                Amount = 120m, CategoryId = entertainment.Id, PaymentMethodId = creditCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-15), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Netflix", Type = TransactionType.Expense,
                Amount = 199m, CategoryId = subscriptions.Id, PaymentMethodId = creditCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-12), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Online Shopping", Type = TransactionType.Expense,
                Amount = 780m, CategoryId = shopping.Id, PaymentMethodId = creditCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-10), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Transfer to Cash", Type = TransactionType.Transfer,
                Amount = 1000m, CategoryId = null, PaymentMethodId = debitCard.Id,
                ToPaymentMethodId = cash.Id, TransactionDate = DateTime.UtcNow.AddDays(-8),
                UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Freelance Payment", Type = TransactionType.Income,
                Amount = 3500m, CategoryId = salary.Id, PaymentMethodId = debitCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-5), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Restaurant Dinner", Type = TransactionType.Expense,
                Amount = 320m, CategoryId = food.Id, PaymentMethodId = creditCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-3), UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Title = "Savings Deposit", Type = TransactionType.Expense,
                Amount = 2000m, CategoryId = savings.Id, PaymentMethodId = debitCard.Id,
                TransactionDate = DateTime.UtcNow.AddDays(-1), UserId = user.Id
            },
        };

            await context.Transactions.AddRangeAsync(transactions);

            // ─── Saving Goals ──────────────────────────────────────────────────
            var savingGoals = new List<SavingGoal>
        {
            new() {
                Id = Guid.NewGuid(), Name = "Emergency Fund",
                TargetAmount = 50000m, CurrentAmount = 12000m,
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(8)),
                StartDate = DateTime.UtcNow.AddMonths(-3),
                IsCompleted = false, UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "New Laptop",
                TargetAmount = 15000m, CurrentAmount = 8500m,
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(3)),
                StartDate = DateTime.UtcNow.AddMonths(-2),
                IsCompleted = false, UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "Vacation Fund",
                TargetAmount = 20000m, CurrentAmount = 20000m,
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-1)),
                StartDate = DateTime.UtcNow.AddMonths(-6),
                IsCompleted = true, UserId = user.Id
            },
        };

            await context.SavingGoals.AddRangeAsync(savingGoals);

            // ─── Subscriptions ─────────────────────────────────────────────────
            var subscriptionsList = new List<Subscription>
        {
            new() {
                Id = Guid.NewGuid(), Name = "Netflix",
                Amount = 199m, Frequency = Frequency.Monthly,
                NextPaymentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(18)),
                IsActive = true, CategoryId = subscriptions.Id,
                PaymentMethodId = creditCard.Id, UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "Spotify",
                Amount = 59m, Frequency = Frequency.Monthly,
                NextPaymentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
                IsActive = true, CategoryId = subscriptions.Id,
                PaymentMethodId = creditCard.Id, UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "Internet Bill",
                Amount = 350m, Frequency = Frequency.Monthly,
                NextPaymentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(12)),
                IsActive = true, CategoryId = subscriptions.Id,
                PaymentMethodId = debitCard.Id, UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "ChatGPT Plus",
                Amount = 620m, Frequency = Frequency.Monthly,
                NextPaymentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(22)),
                IsActive = true, CategoryId = subscriptions.Id,
                PaymentMethodId = creditCard.Id, UserId = user.Id
            },
        };

            await context.Subscriptions.AddRangeAsync(subscriptionsList);

            // ─── Investments ───────────────────────────────────────────────────
            var investmentsList = new List<Investment>
        {
            new() {
                Id = Guid.NewGuid(), Name = "Gold",
                Type = InvestmentType.Gold, Unit = InvestmentUnit.Grams,
                Quantity = 50m, BuyPricePerUnit = 3200m,
                BuyDate = DateTime.UtcNow.AddMonths(-6),
                Notes = "Physical gold bars", UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "Apple Stock",
                Type = InvestmentType.Stock, Unit = InvestmentUnit.Shares,
                Quantity = 10m, BuyPricePerUnit = 4500m,
                BuyDate = DateTime.UtcNow.AddMonths(-3),
                Notes = "AAPL via trading app", UserId = user.Id
            },
            new() {
                Id = Guid.NewGuid(), Name = "Silver",
                Type = InvestmentType.Silver, Unit = InvestmentUnit.Grams,
                Quantity = 200m, BuyPricePerUnit = 38m,
                BuyDate = DateTime.UtcNow.AddMonths(-4),
                Notes = null, UserId = user.Id
            },
        };

            await context.Investments.AddRangeAsync(investmentsList);
            await context.SaveChangesAsync();
        }
    }

}
