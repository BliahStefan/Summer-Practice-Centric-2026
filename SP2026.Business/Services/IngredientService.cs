using Mapster;
using Microsoft.EntityFrameworkCore;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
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

        public async Task<Ingredient> AddIngredientAsync(string ingredientName)
        {
            var exists = await _ingredientRepository.GetByNameAsync(ingredientName);
            if (exists != null) throw new ElementAlreadyExists("Ingredient with this name already exists");

            var ingredientEntity = new IngredientEntity { Name = ingredientName };
            ingredientEntity = await _ingredientRepository.UpdateAsync(ingredientEntity);
            if (ingredientEntity == null) throw new DBUpdateException("Could not save ingredient");
            return ingredientEntity.Adapt<Ingredient>();
        }


        public async Task<List<Ingredient>> GetIngredientsAsync()
        {
            var ingredients = await _ingredientRepository.GetAllAsync();
            if (ingredients == null) throw new DBFetchException("Could not fetch ingredients");
            return ingredients.Adapt<List<Ingredient>>();
        }

        public async Task ValidateIngredientIdsAsync(List<Guid> ingredientIds)
        {
            if (ingredientIds == null || !ingredientIds.Any()) return;

            var distinctIds = ingredientIds.Distinct().ToList();

            var existingIngredients = await _ingredientRepository.GetByIdsAsync(distinctIds);

            if (existingIngredients.Count != distinctIds.Count)
            {
                throw new ElementNotFoundException("One or more ingredient IDs are invalid.");
            }
        }
    }
}
