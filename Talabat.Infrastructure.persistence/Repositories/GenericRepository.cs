using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Talabat.Domain.Contracts;
using Talabat.Domain.Entities.Product;
using Talabat.Infrastructure.persistence.Data;

namespace Talabat.Infrastructure.persistence.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepositories<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        private readonly StoreContext _context;

        public GenericRepository(StoreContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<TEntity>> GetAllAsync(bool withTracking = false)
        {
            if (typeof(TEntity).Name == "Product")
                return withTracking ?
                    (IEnumerable<TEntity>) await _context.Set<Product>().Include(p => p.Brand).Include(p => p.Category).ToListAsync()
                  : (IEnumerable<TEntity>) await _context.Set<Product>().Include(p => p.Brand).Include(p => p.Category).AsNoTracking().ToListAsync();

            return withTracking ?
                      await _context.Set<TEntity>().ToListAsync()
                    : await _context.Set<TEntity>().AsNoTracking().ToListAsync();

        }
        public async Task<TEntity?> GetByIdAsync(TKey id)
             => await _context.Set<TEntity>().FindAsync(id);
        
        public async Task AddAsync(TEntity entity)
            => await _context.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity)
            =>  _context.Set<TEntity>().Update(entity);
        
        public void Delete(TEntity entity)
            =>  _context.Set<TEntity>().Remove(entity);
    }
}
