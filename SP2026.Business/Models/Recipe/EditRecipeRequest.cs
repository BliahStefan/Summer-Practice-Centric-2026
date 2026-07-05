using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Recipe;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Models
{
    public class EditRecipeRequest
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public List<Ingredient> RecipeIngredients { get; set; }= new List<Ingredient>();
        public List<IFormFile> ExtraPhotos { get; set; }=new List<IFormFile>();
        public List<Guid> DeletedPhotos { get; set; } = new List<Guid>();

    }
}
