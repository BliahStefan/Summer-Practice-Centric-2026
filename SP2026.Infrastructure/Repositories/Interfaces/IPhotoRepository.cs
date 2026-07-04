using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IPhotoRepository
    {
        Task<PhotoEntity> GetPhotoAsync(Guid photoId);
        Task<PhotoEntity> UploadPhotoAsync(PhotoEntity photo);
        Task<List<PhotoEntity>> GetRecipePhotosAsync(Guid recipeId);
        Task<bool> DeletePhotoAsync(Guid photoId);
    }
}
