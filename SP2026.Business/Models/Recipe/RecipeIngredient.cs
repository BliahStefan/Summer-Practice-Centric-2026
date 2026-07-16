using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SP2026.Business.Models.Recipe
{
    public class RecipeIngredient
    {
        public Guid IngredientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string MeasurementUnit { get; set; } = string.Empty;
    }
}
