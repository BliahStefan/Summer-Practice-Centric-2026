using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class PhotoRepository : RepositoryBase<RecipePhotoEntity>, IPhotoRepository
    {
        public PhotoRepository(MyDbContext context) : base(context)
        {
        }

        public async Task<List<RecipePhotoEntity>> GetRecipePhotosAsync(Guid recipeId)
        {
            return await _context.RecipePhotos
                .Where(p => p.RecipeId == recipeId)
                .Include(p => p.User)
                .ToListAsync();
        }
    }
}