using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class RecipeRepository : RepositoryBase<RecipeEntity>, IRecipeRepository
    {
        public RecipeRepository(MyDbContext context) : base(context)
        {
        }

        public async Task<List<RecipeEntity>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Recipes.Where(cat => cat.Category == (Category)categoryId).ToListAsync();
        }

        public async Task<List<RecipeEntity>> GetByCookTimeAsync(int cookTime)
        {
            return await _context.Recipes.Where(cokT => cokT.CookTime == cookTime).ToListAsync();
        }

        public async Task<List<RecipeEntity>> GetByDifficultyAsync(int difficultyId)
        {
            return await _context.Recipes.Where(dff => dff.Difficulty == (Difficulty)difficultyId).ToListAsync();
        }

        public async Task<List<RecipeEntity>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Recipes.Where(u => u.UserId == userId).ToListAsync();
        }
    }
}