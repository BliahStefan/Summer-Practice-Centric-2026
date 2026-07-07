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
        public string Name { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public int Category { get; set; }
        public int PrepTime { get; set; }
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public string AddedIngredientsJSON { get; set; } = string.Empty;
        public string RemovedIngredientsJSON { get; set; } = string.Empty;
        public List<IFormFile> ExtraPhotos { get; set; }=new List<IFormFile>();
        public string DeletedPhotosJSON { get; set; } = string.Empty;

    }
}
