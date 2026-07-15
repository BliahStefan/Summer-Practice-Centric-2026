

using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;

namespace SP2026.Business.Services.Interfaces
{
    public interface IRecipeService
    {
        //get methods
        IQueryable<Recipe> GetAllRecipesQueryable();

        //upload method
        Task<Recipe> UploadRecipeAsync(CreateRecipeRequest createRecipe); 

        //edit method
        Task<Recipe> EditRecipeAsync(EditRecipeRequest editRecipe);

        //delete method
        Task<bool> DeleteRecipeAsync(Guid id);

    }
}
