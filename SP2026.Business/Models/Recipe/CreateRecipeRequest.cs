using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Recipe;


namespace SP2026.Business.Models.Models
{
    public class CreateRecipeRequest
    {
        public string RecipeName { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public int Category { get; set; }
        public int PrepTime { get; set; }
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public List<AddIngredient> RecipeIngredients { get; set; } = new();

    }
}
