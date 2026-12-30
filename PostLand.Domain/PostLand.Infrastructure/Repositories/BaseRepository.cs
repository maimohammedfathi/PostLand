using Microsoft.EntityFrameworkCore;
using PostLandApplication.Interfaces;
using PostLandInfrastructure.Context;

namespace PostLandInfrastructure.Repositories
{
    public class BaseRepository<T> : IGRepository<T> where T : class
    {
        protected readonly PostDbContext _context;

        public BaseRepository(PostDbContext context)
        {
            _context=context;
        }
        public async Task<T> GetByIdAsync(Guid id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<IReadOnlyList<T>> ListAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
           await _context.Set<T>().AddAsync(entity);
           return entity;
        }
        // Changes are saved by the unit of work, not by the repository.
        public Task UpdateAsync(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }
        public Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }
    }
}
