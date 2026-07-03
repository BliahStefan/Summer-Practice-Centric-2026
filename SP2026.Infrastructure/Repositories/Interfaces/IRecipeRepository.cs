using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace SP2026.Infrastructure.Repositories.Interfaces
{
    internal interface IRecipeRepository
    {
        //get methods
        Task<List<RecipeEntity>> GetAllRecipesAsync();
        Task<RecipeEntity?> GetRecipeByIdAsync(Guid id);
        Task<List<RecipeEntity>> GetByCategoryAsync(int categoryId);
        Task<List<RecipeEntity>> GetByCookTimeAsync(int cookTime);
        Task<List<RecipeEntity>> GetByDifficultyAsync(int difficultyId);
        Task<List<RecipeEntity>> GetByUserIdAsync(Guid userId);

        //create methods
        Task<bool> UploadRecipeAsync(RecipeEntity recipe);

        //edit methods
        Task<bool> EditRecipeAsync(RecipeEntity recipe);

        //delete
        Task<bool> DeleteRecipeAsync(Guid recipeId);

    }
}
