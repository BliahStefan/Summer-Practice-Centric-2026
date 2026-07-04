using SP2026.Infrastructure.Entities;
<<<<<<< HEAD
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IPhotoRepository : IRepositoryBase<RecipePhotoEntity>
    {
        Task<List<RecipePhotoEntity>> GetRecipePhotosAsync(Guid recipeId);
    }
}