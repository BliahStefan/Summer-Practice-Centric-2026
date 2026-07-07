using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;
using SP2026.Business.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using SP2026.Infrastructure.Repositories.Interfaces;
using Mapster;
using SP2026.Infrastructure.Entities;
using System.Data.Common;

namespace SP2026.Business.Services
{
    public sealed class FilesService : IFilesService
    {
        private readonly string _uploadsPath;
        private static readonly IDictionary<string, string> contentTypesByExtension = new Dictionary<string, string>()
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg"},
            { ".png", "image/png" },
            { ".pdf", "application/pdf" }
        };
        private readonly IPhotoRepository _photoRepository;
        private readonly string _uploadsFolder = "wwwroot/uploads";

        public FilesService(IWebHostEnvironment env,IPhotoRepository photoRepository)
        {
            _photoRepository = photoRepository;
            _uploadsPath = Path.Combine(env.ContentRootPath, _uploadsFolder);
            Directory.CreateDirectory(_uploadsPath);
        }

        public FileDownloadResult? GetFile(string filePath)
        {
            var fileName = Path.GetFileName(filePath);
            if (!File.Exists(filePath))
                return null;

            var contentType = contentTypesByExtension.TryGetValue(Path.GetExtension(fileName).ToLowerInvariant(), out var value) ? value : "application/octet-stream";

            return new FileDownloadResult(filePath, contentType, fileName);
        }

        public async Task<RecipePhoto> UploadAsync(IFormFile file)
        {
            var fileId = Guid.NewGuid();
            var fileName = $"{fileId}{Path.GetExtension(file.FileName)}";
            var filePath = $"{_uploadsPath}/{fileName}";
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var recipePhoto = new RecipePhoto{
                Id = fileId,
                ImgPath = $"uploads/{fileName}",
            };

            return recipePhoto;
        }

        
        public async Task DeletePhotoAsync(Guid photoId)
        {
            var recipePhotoEntity = await _photoRepository.GetByIdAsync(photoId);

            if(recipePhotoEntity == null) return;

            var fileName = Path.GetFileName(recipePhotoEntity.ImgPath);
            var photoPath = Path.Join(_uploadsPath,fileName);

            if(!File.Exists(photoPath)) return;
            File.Delete(photoPath);
        }
    }
}
