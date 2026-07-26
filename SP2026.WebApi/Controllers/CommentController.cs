using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Auth;
using SP2026.Business.Models.Comments;
using SP2026.Business.Services.Interfaces;
namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("recipe/{id}")]
        public async Task<ActionResult<List<Comment>>> GetRecipeCommentsAsync(Guid id)
        {
            var comments = await _commentService.GetRecipeCommentsAsync(id);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<ActionResult<Comment>> PostCommentAsync(CreateCommentRequest createComment)
        {
            var comment = await _commentService.PostCommentAsync(createComment);
            return Ok(comment);
        }

        [HttpPut]
        public async Task<ActionResult<Comment>> EditCommentAsync(EditCommentRequest editComment)
        {
            var comment = await _commentService.EditCommentAsync(editComment);
            return Ok(comment);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCommentAsync(Guid id)
        {
            await _commentService.DeleteCommentAsync(id);
            return Ok();
        }

    }
}