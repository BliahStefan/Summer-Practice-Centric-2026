using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IFilesService
    {
        Task<RecipePhoto> UploadAsync(IFormFile file);
        FileDownloadResult? GetFile(string fileName);
        Task<bool> DeletePhotoAsync(Guid photoId);

    }
}
