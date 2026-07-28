using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;
using Shouldly;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Files;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SP2026.UnitTest.Services
{
    public class FilesServiceTest : IDisposable
    {
        private readonly Mock<IWebHostEnvironment> _envMock = new();
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock = new();
        private readonly Mock<IUserInfoService> _userInfoServiceMock = new();
        private readonly Mock<IPhotoRepository> _photoRepositoryMock = new();
        private readonly Mock<IValidator<PhotoUploadRequest>> _photoValidatorMock = new();

        private readonly FilesService _sut;
        private readonly string _tempDirectory;

        public FilesServiceTest()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_tempDirectory);

            _envMock.Setup(e => e.ContentRootPath).Returns(_tempDirectory);

            _sut = new FilesService(
                _envMock.Object,
                _recipeRepositoryMock.Object,
                _userInfoServiceMock.Object,
                _photoRepositoryMock.Object,
                _photoValidatorMock.Object);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, true);
            }
        }

        [Fact]
        public void When_GetFile_AndFileExists_Then_ReturnsFileDownloadResult()
        {
            var fileName = "testimage.jpg";
            var filePath = Path.Combine(_tempDirectory, fileName);
            File.WriteAllText(filePath, "dummy content");

            var result = _sut.GetFile(filePath);

            result.ShouldNotBeNull();
            result.FileName.ShouldBe(fileName);
            result.ContentType.ShouldBe("image/jpeg");
        }

        [Fact]
        public void When_GetFile_AndFileDoesNotExist_Then_ReturnsNull()
        {
            var filePath = Path.Combine(_tempDirectory, "nonexistent.jpg");

            var result = _sut.GetFile(filePath);

            result.ShouldBeNull();
        }

        [Fact]
        public async Task When_UploadAsync_AndRecipeDoesNotExist_Then_ThrowsElementNotFoundException()
        {
            var request = new PhotoUploadRequest { RecipeId = Guid.NewGuid(), Photo = new Mock<IFormFile>().Object };

            _photoValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(request.RecipeId)).ReturnsAsync((RecipeEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.UploadAsync(request));
        }

        [Fact]
        public async Task When_UploadAsync_AndValidRequest_Then_UploadsAndReturnsRecipePhoto()
        {
            var recipeId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("photo.png");
            fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new PhotoUploadRequest { RecipeId = recipeId, Photo = fileMock.Object };
            var existingRecipe = new RecipeEntity { Id = recipeId, Photos = new List<RecipePhotoEntity>() };

            _photoValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(s => s.GetCurrentUserId()).Returns(userId);
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync(existingRecipe);
            _photoRepositoryMock.Setup(p => p.AddAsync(It.IsAny<RecipePhotoEntity>()))
                .ReturnsAsync((RecipePhotoEntity p) => p);

            _recipeRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<RecipeEntity>()))
                .ReturnsAsync((RecipeEntity r) => r);

            var result = await _sut.UploadAsync(request);

            result.ShouldNotBeNull();
            result.RecipeId.ShouldBe(recipeId);
            result.ImgPath.ShouldEndWith(".png");
            _photoRepositoryMock.Verify(p => p.AddAsync(It.IsAny<RecipePhotoEntity>()), Times.Once);
        }

        [Fact]
        public async Task When_UploadAsync_AndUpdateFails_Then_ThrowsDBUpdateException()
        {
            var recipeId = Guid.NewGuid();
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("photo.png");

            var request = new PhotoUploadRequest { RecipeId = recipeId, Photo = fileMock.Object };
            var existingRecipe = new RecipeEntity { Id = recipeId, Photos = new List<RecipePhotoEntity>() };

            _photoValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(s => s.GetCurrentUserId()).Returns(Guid.NewGuid());
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync(existingRecipe);
            _recipeRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<RecipeEntity>())).ReturnsAsync((RecipeEntity?)null);

            await Should.ThrowAsync<DBUpdateException>(async () => await _sut.UploadAsync(request));
        }

        [Fact]
        public async Task When_DeletePhotoAsync_AndPhotoDoesNotExist_Then_ThrowsElementNotFoundException()
        {
            var photoId = Guid.NewGuid();
            _photoRepositoryMock.Setup(p => p.GetByIdAsync(photoId)).ReturnsAsync((RecipePhotoEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.DeletePhotoAsync(photoId));
        }

        [Fact]
        public async Task When_DeletePhotoAsync_AndUserNotOwnerOrAdmin_Then_ThrowsUnauthorizedException()
        {
            var photoId = Guid.NewGuid();
            var photoEntity = new RecipePhotoEntity { Id = photoId, UserId = Guid.NewGuid(), ImgPath = "test.jpg" };

            _photoRepositoryMock.Setup(p => p.GetByIdAsync(photoId)).ReturnsAsync(photoEntity);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(Guid.NewGuid());
            _userInfoServiceMock.Setup(u => u.IsAdmin()).Returns(false);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.DeletePhotoAsync(photoId));
        }

        [Fact]
        public async Task When_DeletePhotoAsync_AndValidRequest_Then_DeletesPhoto()
        {
            var userId = Guid.NewGuid();
            var photoId = Guid.NewGuid();

            var relativePath = "uploads/testdelete.jpg";

           
            var fullPath = Path.Combine(_tempDirectory, "wwwroot", relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, "dummy content");

            var photoEntity = new RecipePhotoEntity { Id = photoId, UserId = userId, ImgPath = relativePath };

            _photoRepositoryMock.Setup(p => p.GetByIdAsync(photoId)).ReturnsAsync(photoEntity);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _photoRepositoryMock.Setup(p => p.DeleteAsync(photoId)).ReturnsAsync(true);

            await _sut.DeletePhotoAsync(photoId);

            _photoRepositoryMock.Verify(p => p.DeleteAsync(photoId), Times.Once);
            File.Exists(fullPath).ShouldBeFalse();
        }
    }
}