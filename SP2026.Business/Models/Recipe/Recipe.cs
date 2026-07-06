using SP2026.Business.Models.Files;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Recipe
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string RecipeName { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<RecipePhoto> Photos { get; set; } = new();
        public List<Ingredient> RecipeIngredients { get; set; } = new();
    }
}
