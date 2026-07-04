using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IPhotoRepository : IRepositoryBase<RecipePhotoEntity>
    {
        Task<List<RecipePhotoEntity>> GetRecipePhotosAsync(Guid recipeId);
    }
}