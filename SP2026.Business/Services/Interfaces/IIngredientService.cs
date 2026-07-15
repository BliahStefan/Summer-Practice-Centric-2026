using SP2026.Business.Models.Recipe;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IIngredientService
    {
        public Task<IngredientResponse> AddIngredientAsync(string ingredientName);
        public Task<List<IngredientResponse>> GetIngredientsAsync();
        public Task<bool> DeleteIngredientAsync(Guid ingredientId);
        public Task ValidateIngredientIdsAsync(List<Guid> ingredientIds);
        
    }
}
