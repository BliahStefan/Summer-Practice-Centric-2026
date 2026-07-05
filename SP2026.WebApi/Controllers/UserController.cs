using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("create")]
        public async Task<ActionResult<User>> CreateUserAsync(User user, string passwordHash)
        {
            var result = await _userService.CreateUserAsync(user, passwordHash);
            if (result is null)
            {
                return Conflict("User already exists.");
            }
            return Ok(result);
        }
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAllAsync()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }
        [HttpGet("Id/{userId}")]
        public async Task<ActionResult<User>> GetByIdAsync(Guid userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user is null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        [HttpGet("name/{name}")]
        public async Task<ActionResult<User>> GetByNameAsync(string name)
        {
            var user = await _userService.GetUserByNameAsync(name);
            if (user is null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        [HttpGet("email/{email}")]
        public async Task<ActionResult<User>> GetByEmailAsync(string email)
        {
            var user = await _userService.GetUserByEmailAsync(email);
            if (user is null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        [HttpDelete("Id/{userId}")]
        public async Task<ActionResult<bool>> DeleteByIdAsync(Guid userId)
        {
            var result = await _userService.DeleteUserAsync(userId);
            if (!result)
            {
                return NotFound("User not found.");
            }
            return Ok(result);
        }
    }
}
