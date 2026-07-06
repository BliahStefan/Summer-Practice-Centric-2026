using System;
using System.Collections.Generic;

namespace SP2026.Infrastructure.Entities
{
    public class IngredientEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<RecipeIngredientEntity> RecipeIngredients { get; set; } = new List<RecipeIngredientEntity>();
    }
}