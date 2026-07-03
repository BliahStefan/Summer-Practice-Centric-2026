using SP2026.Business.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    internal interface IRecipeService
    {
        //get methods
        Task<List<GetRecipeRequest>> GetAllRecipesAsync();
        Task<List<GetRecipeRequest>> GetRecipeByUserIdAsync(Guid userId);
        Task<List<GetRecipeRequest>> GetRecipeByCategoryAsync(Guid categoryId);
        Task<List<GetRecipeRequest>> GetRecipeByDifficultyAsync(int difficultyId);
        Task<List<GetRecipeRequest>> GetRecipeByCookTimeAsync(int cookTime);

        //upload method
        Task<bool> UploadRecipeAsync(CreateRecipeRequest createRecipe); 

        //edit method
        Task<bool> EditRecipeAsync(EditRecipeRequest editRecipe);

        //delete method
        Task<bool> DeleteRecipeAsync(Guid id);

    }
}
