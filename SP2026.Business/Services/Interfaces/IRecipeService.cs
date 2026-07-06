

using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;

namespace SP2026.Business.Services.Interfaces
{
    public interface IRecipeService
    {
        //get methods
        Task<List<Recipe>> GetAllRecipesAsync();
        Task<Recipe?> GetRecipeByIdAsync(Guid id);
        Task<List<Recipe>> GetRecipeByUserIdAsync(Guid userId);
        Task<List<Recipe>> GetRecipeByCategoryAsync(int categoryId);
        Task<List<Recipe>> GetRecipeByDifficultyAsync(int difficultyId);
        Task<List<Recipe>> GetRecipeByCookTimeAsync(int cookTime);

        //upload method
        Task<Recipe> UploadRecipeAsync(CreateRecipeRequest createRecipe); 

        //edit method
        Task<Recipe> EditRecipeAsync(EditRecipeRequest editRecipe);

        //delete method
        Task<bool> DeleteRecipeAsync(Guid id);

    }
}
