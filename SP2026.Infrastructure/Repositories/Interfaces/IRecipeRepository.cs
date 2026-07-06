using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IRecipeRepository : IRepositoryBase<RecipeEntity>
    {
        Task<List<RecipeEntity>> GetByCategoryAsync(int categoryId);
        Task<List<RecipeEntity>> GetByCookTimeAsync(int cookTime);
        Task<List<RecipeEntity>> GetByDifficultyAsync(int difficultyId);
        Task<List<RecipeEntity>> GetByUserIdAsync(Guid userId);
    }
}