using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace SP2026.Business.Models.Models
{
    public class CreateRecipeRequest
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public int Difficulty { get; set; }
        public string Description { get; set; }
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public List<IFormFile> Photos { get; set; } = new();

    }
}
