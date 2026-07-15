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

        public new async Task<List<RecipeEntity>> GetAllAsync()
        {
            return await _context.Recipes
                .Include(r => r.User)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Photos) 
                    .ThenInclude(p => p.User)
                .AsSplitQuery()
                .ToListAsync();
        }

        public new async Task<RecipeEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Recipes.Include(r => r.User)
                                        .Include(r => r.RecipeIngredients)
                                            .ThenInclude(ri => ri.Ingredient)
                                        .Include(r => r.Photos)
                                            .ThenInclude(p => p.User)
                                        .AsSplitQuery()
                                        .FirstOrDefaultAsync(r => r.Id == id);

        }
        //2 modele separate pentru o reteta individuala si mai multe
        public async Task<List<RecipeEntity>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Recipes.Where(cat => cat.Category == (Category)categoryId)
                .Include(r => r.User)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Photos)
                    .ThenInclude(p => p.User)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<List<RecipeEntity>> GetByCookTimeAsync(int cookTime)
        {
            return await _context.Recipes.Where(cokT => cokT.CookTime == cookTime)
                .Include(r => r.User)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Photos)
                    .ThenInclude(p => p.User)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<List<RecipeEntity>> GetByDifficultyAsync(int difficultyId)
        {
            return await _context.Recipes.Where(dff => dff.Difficulty == (Difficulty)difficultyId)
                .Include(r => r.User)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Photos)
                    .ThenInclude(p => p.User)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<List<RecipeEntity>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Recipes.Where(u => u.UserId == userId)
                .Include(r => r.User)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Photos)
                    .ThenInclude(p => p.User)
                .AsSplitQuery()
                .ToListAsync();
        }        

        public new async Task<RecipeEntity?> AddAsync(RecipeEntity entity)
        {
            await _context.Recipes.AddAsync(entity);
            var affectedRows = await _context.SaveChangesAsync();
            if (affectedRows == 0) return null;

            return await _context.Recipes
                        .Include(r => r.User)
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Ingredient)
                    .Include(r => r.Photos)
                        .ThenInclude(p => p.User)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(r => r.Id == entity.Id);

        }
    }
}