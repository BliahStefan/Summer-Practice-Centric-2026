using SP2026.Business.Models.Files;
using SP2026.Business.Models.Images;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Recipe
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string RecipeName { get; set; }
        public string Difficulty { get; set; }
        public string Description { get; set; }
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<RecipePhoto> Photos { get; set; } = new();
        public List<Ingredient> RecipeIngredients { get; set; } = new();
    }
}
