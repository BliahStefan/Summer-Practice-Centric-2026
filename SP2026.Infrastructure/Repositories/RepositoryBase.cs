using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
namespace SP2026.Infrastructure.Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly MyDbContext _context;
        protected RepositoryBase(MyDbContext context)
        {
            _context = context;
        }

        public async Task<T?> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            var affectedRows= await _context.SaveChangesAsync();
            return affectedRows > 0 ? entity : null;

        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var result = await _context.Set<T>().FindAsync(id);
            if(result == null)
            {
                return false;
            }
            _context.Set<T>().Remove(result);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        public IQueryable<T> GetAllQueryable()
        {
            return _context.Set<T>().AsNoTracking();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _context.Set<T>().FindAsync(id);
        
        }

        public async Task<T?> UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? entity : null;
        }
    }
}
