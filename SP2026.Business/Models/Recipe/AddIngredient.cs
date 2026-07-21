using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Recipe
{
    public class AddIngredient
    {
        public Guid IngredientId { get; set; }
        public decimal Quantity { get; set; }
        public int MeasurementUnit { get; set; }
    }
}
