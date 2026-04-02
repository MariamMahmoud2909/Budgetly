namespace Budgetly.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private readonly Dictionary<string, object> _repositories = new();

        public UnitOfWork(AppDbContext dbContext) => _dbContext = dbContext;

        public Task<int> CompleteAsync() => _dbContext.SaveChangesAsync();

        public ValueTask DisposeAsync() => _dbContext.DisposeAsync();

        public IGenericRepository<TEntity> Repository<TEntity>()
        where TEntity : BaseEntity
        {
            var key = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(key))
                _repositories[key] = new GenericRepository<TEntity>(_dbContext);

            return (IGenericRepository<TEntity>)_repositories[key]!;
        }
    }
}
