using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http;
using Moq;
using SP2026.Business.Models.Files;
using SP2026.WebApi.Validations;
using Xunit;

namespace SP2026.UnitTest.Validations
{
    public class PhotoUploadValidatorTest
    {
        private readonly PhotoUploadValidator _sut;

        public PhotoUploadValidatorTest()
        {
            _sut = new PhotoUploadValidator();
        }

        private Mock<IFormFile> GetValidFileMock()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("test_image.png");
            fileMock.Setup(f => f.ContentType).Returns("image/png");
            fileMock.Setup(f => f.Length).Returns(1024);
            return fileMock;
        }

        [Fact]
        public void When_RequestIsValid_Expect_NotHavingValidationErrors()
        {
            var request = new PhotoUploadRequest
            {
                Photo = GetValidFileMock().Object
            };

            var result = _sut.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void When_PhotoIsNull_Expect_HavingValidationError()
        {
            var request = new PhotoUploadRequest
            {
                Photo = null
            };

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Photo)
                  .WithErrorMessage("You must upload an image.");
        }

        [Theory]
        [InlineData("document.pdf")]
        [InlineData("image.gif")]
        [InlineData("text.txt")]
        public void When_PhotoHasInvalidExtension_Expect_HavingValidationError(string fileName)
        {
            var fileMock = GetValidFileMock();
            fileMock.Setup(f => f.FileName).Returns(fileName);

            var request = new PhotoUploadRequest
            {
                Photo = fileMock.Object
            };

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Photo)
                  .WithErrorMessage("Only JPG or PNG files are allowed.");
        }

        [Fact]
        public void When_PhotoSizeExceedsLimit_Expect_HavingValidationError()
        {
            var fileMock = GetValidFileMock();
            fileMock.Setup(f => f.Length).Returns(5242881);

            var request = new PhotoUploadRequest
            {
                Photo = fileMock.Object
            };

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Photo)
                  .WithErrorMessage("Image size cannot exceed 5MB.");
        }
    }
}