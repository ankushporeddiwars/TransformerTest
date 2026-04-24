using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public abstract class TestRepository<T> : ITestRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly ILogger _logger;
        protected readonly DbSet<T> _dbSet;

        protected TestRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            try
            {
                return await _dbSet.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{typeof(T).Name}: GetByIdAsync failed for ID {id}", ex);
                throw;
            }
        }

        public abstract Task<IEnumerable<T>> GetByTransformerTestIdAsync(int transformerTestId);

        public virtual async Task<IEnumerable<T>> GetByTransformerTestNLLAsync(int transformerTestId, int lotId, string serialNumber)
        {
            try { return await GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"{typeof(T).Name}: GetByTransformerTestNLLAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public abstract Task<T?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber);

        public virtual async Task<T> AddAsync(T entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{typeof(T).Name}: AddAsync failed", ex);
                throw;
            }
        }

        public virtual async Task UpdateAsync(T entity)
        {
            try
            {
                var idValue = entity.GetType().GetProperty("Id")!.GetValue(entity);
                var tracked = _context.ChangeTracker.Entries<T>()
                    .FirstOrDefault(e => e.Property("Id").CurrentValue!.Equals(idValue));

                if (tracked != null)
                    tracked.CurrentValues.SetValues(entity);
                else
                    _dbSet.Update(entity);

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{typeof(T).Name}: UpdateAsync failed", ex);
                throw;
            }
        }

        public virtual async Task DeleteAsync(int id)
        {
            try
            {
                var entity = await GetByIdAsync(id);
                if (entity != null)
                {
                    _dbSet.Remove(entity);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"{typeof(T).Name}: DeleteAsync failed for ID {id}", ex);
                throw;
            }
        }
    }
}
