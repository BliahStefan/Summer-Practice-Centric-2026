using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class IngredientRepository : RepositoryBase<IngredientEntity>, IIngredientRepository
    {
        public IngredientRepository(MyDbContext context) : base(context)
        {
        }

        public async Task<IngredientEntity?> GetByNameAsync(string name)
        {
            return await _context.Ingredients.FirstOrDefaultAsync(i => i.Name == name);
        }

        public async Task<List<IngredientEntity>> GetByIdsAsync(List<Guid> ids)
        {
            if (ids == null || !ids.Any()) return new List<IngredientEntity>();

            return await _context.Ingredients
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();
        }

    }
}