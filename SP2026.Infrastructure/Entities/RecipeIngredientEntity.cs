using System;

namespace SP2026.Infrastructure.Entities
{
    public class RecipeIngredientEntity
    {
        public Guid RecipeId { get; set; }
        public Guid IngredientId { get; set; }
        public string Quantity { get; set; } = string.Empty;

        public RecipeEntity Recipe { get; set; } = null!;
        public IngredientEntity Ingredient { get; set; } = null!;
    }
}