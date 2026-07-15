using FluentValidation;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;

namespace SP2026.WebApi.Validations
{
  
    public class PhotoUploadValidator : AbstractValidator<PhotoUploadRequest>
    {
        public PhotoUploadValidator()
        {
            RuleFor(x => x.Photo)
                .NotNull().WithMessage("You must upload an image.");

            RuleFor(x => x.Photo)
                .Must(ValidFileType).WithMessage("Only JPG or PNG files are allowed.")
                .Must(ValidFileSize).WithMessage("Image size cannot exceed 5MB.");
        }

        private bool ValidFileType(IFormFile? file)
        {
            if (file == null) return false;
            var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
            return extension == ".jpg" || extension == ".jpeg" || extension == ".png";
        }

        private bool ValidFileSize(IFormFile? file)
        {
            if (file == null) return false;
            return file.Length <= 5242880; 
        }
    }
}
