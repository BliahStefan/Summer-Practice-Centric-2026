using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Recipe;

namespace SP2026.Business.Models.Models
{
    public class CreateRecipeRequest
    {
        public Guid UserId { get; set; }
        public string RecipeName { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public List<IFormFile> Photos { get; set; } = new();
        public string RecipeIngredientsJSON { get; set; } = string.Empty;

    }
}
