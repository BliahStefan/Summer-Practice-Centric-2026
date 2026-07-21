using SP2026.Business.Models.Auth;
using SP2026.Business.Models.Files;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Recipe
{
    public class RecipeListDTO
    {
        public Guid Id { get; set; }
        public string RecipeName { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int PrepTime { get; set; }
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public UserDTO User { get; set; }
    }
}
