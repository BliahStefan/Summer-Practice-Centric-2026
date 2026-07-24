using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class RecipeRepository : RepositoryBase<RecipeEntity>,IRecipeRepository
    {
        public RecipeRepository(MyDbContext context) : base(context)
        {
            
        }

        public new async Task<RecipeEntity?> GetByIdAsync(Guid id)
        {
            return _context.Recipes
                .Include(r => r.User)
                .Include(r => r.Photos)
                    .ThenInclude(p => p.User)
                .Include(r => r.Comments)
                    .ThenInclude(c => c.User)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefault(r => r.Id == id);
        }

    }
}