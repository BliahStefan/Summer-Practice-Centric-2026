using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Files
{
    public class RecipePhoto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid RecipeId { get; set; }
        public string ImgPath { get; set; }
    }
}
