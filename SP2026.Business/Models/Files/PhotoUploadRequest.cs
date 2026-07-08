using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Files
{
    public class PhotoUploadRequest
    {
        public IFormFile Photo { get; set; }
        public Guid RecipeId { get; set; }
    }
}
