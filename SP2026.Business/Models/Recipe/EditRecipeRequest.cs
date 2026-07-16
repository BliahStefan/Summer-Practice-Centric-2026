using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Recipe;
using SP2026.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Models
{
    public class EditRecipeRequest
    {
        public Guid Id { get; set; }
        public string RecipeName { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public int Category { get; set; }
        public int PrepTime { get; set; }
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public List<AddIngredient> AddedIngredients { get; set; } = new();
        public List<Guid> RemovedIngredients { get; set; } = new();
        

    }
}
