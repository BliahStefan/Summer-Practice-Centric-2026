using SP2026.Infrastructure.Enums;
using System;

namespace SP2026.Infrastructure.Entities
{
    public class RecipeIngredientEntity
    {
        public Guid RecipeId { get; set; }
        public Guid IngredientId { get; set; }
        public decimal Quantity { get; set; } = 0;
        public MeasurementUnit MeasurementUnit { get; set; }

        public RecipeEntity Recipe { get; set; } = null!;
        public IngredientEntity Ingredient { get; set; } = null!;
    }
}