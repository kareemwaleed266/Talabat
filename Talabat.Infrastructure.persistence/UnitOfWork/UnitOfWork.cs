using System.Collections.Concurrent;
using Talabat.Domain.Contracts;
using Talabat.Infrastructure.persistence.Data;
using Talabat.Infrastructure.persistence.Repositories;

namespace Talabat.Infrastructure.persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _context;
        private readonly ConcurrentDictionary<string, object> _repositories;
        public UnitOfWork(StoreContext context)
        {
            _context = context;
            _repositories = new ();
        }
        public IGenericRepositories<TEntity, TKey> Repository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>
            where TKey : IEquatable<TKey>
        {
            #region MyRegion
            //var type = typeof(TEntity).Name;
            //if (_repositories.ContainsKey(type))
            //    return (IGenericRepositories<TEntity, TKey>)_repositories[type];

            //var repository = new GenericRepository<TEntity, TKey>(_context);
            //_repositories.Add(type, repository);

            //return repository; 
            #endregion
            
            return (IGenericRepositories<TEntity, TKey>)_repositories.GetOrAdd(typeof(TEntity).Name,
                new GenericRepository<TEntity, TKey>(_context));
        }
        
        public Task<int> CompleteAsync()
            => _context.SaveChangesAsync();

        public ValueTask DisposeAsync()
            => _context.DisposeAsync();

    }
    
}
