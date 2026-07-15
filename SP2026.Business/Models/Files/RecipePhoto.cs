using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Files
{
    public class RecipePhoto
    {
        public Guid Id { get; set; }
        public UserDTO User { get; set; } = new UserDTO();
        public Guid RecipeId { get; set; }
        public string ImgPath { get; set; } = string.Empty;
    }
}
