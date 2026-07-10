using Mapster;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services
{
    public class IngredientService : IIngredientService
    {
        private readonly IIngredientRepository _ingredientRepository;

        public IngredientService(IIngredientRepository ingredientRepository)
        {
            _ingredientRepository = ingredientRepository;
        }

        public async Task<List<IngredientResponse>> GetIngredientsAsync()
        {
            var ingredients = await _ingredientRepository.GetAllAsync();
            if (ingredients == null) throw new Exception("Could not fetch ingredients");
            return ingredients.Adapt<List<IngredientResponse>>();
        }
    }
}
