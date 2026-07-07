using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Recipe
{
    public class IngredientDTO
    {
        public Guid IngredientId { get; set; }
        public string Quantity { get; set; } = string.Empty;
    }
}
