using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IFilesService
    {
        IQueryable<RecipePhoto> GetPhotosQueryable();
        Task<List<RecipePhoto>> GetPhotosByRecipeIdAsync(Guid recipeId);
        Task<RecipePhoto> UploadAsync(PhotoUploadRequest uploadRequest);
        FileDownloadResult? GetFile(string fileName);
        Task DeletePhotoAsync(Guid photoId);

    }
}
