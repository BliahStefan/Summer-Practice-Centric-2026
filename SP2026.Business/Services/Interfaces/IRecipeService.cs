

using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;

namespace SP2026.Business.Services.Interfaces
{
    public interface IRecipeService
    {
        //get methods
        IQueryable<RecipeListDTO> GetAllRecipesQueryable();
        Task<RecipeDetailDTO?> GetByIdAsync(Guid id);

        //upload method
        Task<RecipeDetailDTO> UploadRecipeAsync(CreateRecipeRequest createRecipe); 

        //edit method
        Task<RecipeDetailDTO> EditRecipeAsync(EditRecipeRequest editRecipe);

        //delete method
        Task<bool> DeleteRecipeAsync(Guid id);

    }
}
