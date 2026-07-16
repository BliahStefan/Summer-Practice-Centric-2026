using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Files;
using SP2026.Business.Services.Interfaces;
using FluentValidation;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : Controller
    {
        private readonly IFilesService _filesService;
        public FileController(IFilesService filesService)
        {
            _filesService = filesService;
        }
        [HttpPost("upload")]
        public async Task<ActionResult<RecipePhoto>> UploadAsync([FromForm] PhotoUploadRequest request)
        {

            var result = await _filesService.UploadAsync(request);
            if (result is null)
            {
                return BadRequest("File upload failed.");
            }
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<RecipePhoto>>> GetAllPhotosAsync()
        {
            var photos = await _filesService.GetAllPhotosAsync();
            if(photos == null)
            {
                return BadRequest("Photo fetching failed");
            }
            return Ok(photos);
        }

        [HttpGet("{fileName}")]
        public ActionResult<FileDownloadResult> GetFile(string fileName)
        {
            var result = _filesService.GetFile(fileName);
            if (result is null)
            {
                return NotFound("File not found.");
            }
            return Ok(result);
        }
        [HttpDelete("{photoId}")]
        public async Task<IActionResult> DeletePhotoAsync(Guid photoId)
        {
            await _filesService.DeletePhotoAsync(photoId);
            return NoContent();
        }
    }
}
