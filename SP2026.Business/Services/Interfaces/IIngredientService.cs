using SP2026.Business.Models.Recipe;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IIngredientService
    {
        public Task<List<IngredientResponse>> GetIngredientsAsync();
    }
}
