using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;
using SP2026.Business.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using SP2026.Infrastructure.Repositories.Interfaces;
using Mapster;
using SP2026.Infrastructure.Entities;
using System.Data.Common;
using FluentValidation;
using SP2026.Business.Exceptions;

namespace SP2026.Business.Services
{
    public sealed class FilesService : IFilesService
    {
        private static readonly IDictionary<string, string> contentTypesByExtension = new Dictionary<string, string>()
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg"},
            { ".png", "image/png" },
            { ".pdf", "application/pdf" }
        };

        private readonly IRecipeRepository _recipeRepository;
        private readonly IUserInfoService _userInfoService;
        private readonly IPhotoRepository _photoRepository;
        private readonly IValidator<PhotoUploadRequest> _photoValidator;
        private readonly string _uploadsBasePath;

        public FilesService(IWebHostEnvironment env,IRecipeRepository recipeRepository,IUserInfoService userInfoService,IPhotoRepository photoRepository, IValidator<PhotoUploadRequest> photoValidator)
        {
            _recipeRepository = recipeRepository;
            _userInfoService = userInfoService;
            _photoRepository = photoRepository;
            _photoValidator = photoValidator;
            _uploadsBasePath = Path.Combine(env.ContentRootPath, "wwwroot");
            Directory.CreateDirectory(Path.Join(_uploadsBasePath,"uploads"));
        }

        public async Task<List<RecipePhoto>> GetPhotosByRecipeIdAsync(Guid recipeId)
        {
            var photoEntities = await _photoRepository.GetRecipePhotosAsync(recipeId);
            return photoEntities.Adapt<List<RecipePhoto>>();
        }

        public IQueryable<RecipePhoto> GetPhotosQueryable()
        {
           return _photoRepository.GetAllQueryable().ProjectToType<RecipePhoto>();
        }

        public FileDownloadResult? GetFile(string filePath)
        {
            var fileName = Path.GetFileName(filePath);
            if (!File.Exists(filePath))
                return null;

            var contentType = contentTypesByExtension.TryGetValue(Path.GetExtension(fileName).ToLowerInvariant(), out var value) ? value : "application/octet-stream";

            return new FileDownloadResult(filePath, contentType, fileName);
        }

        public async Task<RecipePhoto> UploadAsync(PhotoUploadRequest uploadRequest)
        {
            _photoValidator.ValidateAndThrow(uploadRequest);

            var userId =  _userInfoService.GetCurrentUserId();
            var recipeEntity = await _recipeRepository.GetByIdAsync(uploadRequest.RecipeId);

            if (recipeEntity is null) throw new ElementNotFoundException($"Recipe with id {uploadRequest.RecipeId} does not exist");

            var file = uploadRequest.Photo;

            var fileId = Guid.NewGuid();
            var fileName = $"{fileId}{Path.GetExtension(file.FileName)}";

            var fullFilePath = $"{_uploadsBasePath}/uploads/{fileName}";

            using var stream = new FileStream(fullFilePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var imgPath = $"uploads/{fileName}";

            var photoEntity = new RecipePhotoEntity
            {
                UserId = userId,
                RecipeId = recipeEntity.Id,
                ImgPath = imgPath,
            };
            
            var savedPhoto = await _photoRepository.AddAsync(photoEntity);
            if (savedPhoto == null) throw new DBUpdateException("Could not update recipe photo");

            return savedPhoto.Adapt<RecipePhoto>();
        }

        
        public async Task DeletePhotoAsync(Guid photoId)
        {
            var recipePhotoEntity = await _photoRepository.GetByIdAsync(photoId);

            if(recipePhotoEntity == null) throw new ElementNotFoundException($"Could not find photo with id {photoId}");

            var photoPath = Path.Join(_uploadsBasePath,recipePhotoEntity.ImgPath);

            var userId = _userInfoService.GetCurrentUserId();
            if (recipePhotoEntity.UserId != userId && !_userInfoService.IsAdmin()) throw new UnauthorizedException("Can not delete photos you don't own");

            await _photoRepository.DeleteAsync(photoId);

            if(!File.Exists(photoPath)) return;
            File.Delete(photoPath);
        }

        
    }
}
