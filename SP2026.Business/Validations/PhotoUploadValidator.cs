using FluentValidation;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;

namespace SP2026.WebApi.Validations
{

    public class PhotoUploadValidator : AbstractValidator<PhotoUploadRequest>
    {
        private const long MaxFileSizeInBytes = 5 * 1024 * 1024;//5 MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly string[] _allowedMimeTypes = { "image/jpeg", "image/png" };

        public PhotoUploadValidator()
        {
            RuleFor(x => x.Photo)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("You must upload an image.")
                .Must(ValidFileType).WithMessage("Only JPG or PNG files are allowed.")
                .Must(ValidFileSize).WithMessage("Image size cannot exceed 5MB.");
        }

        private bool ValidFileType(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName)?.ToLower();
            if (string.IsNullOrEmpty(extension) || !_allowedExtensions.Contains(extension))
            {
                return false;
            }

            return _allowedMimeTypes.Contains(file.ContentType.ToLower());
        }

        private bool ValidFileSize(IFormFile file)
        {
            return file.Length <= MaxFileSizeInBytes;
        }
    }
}
