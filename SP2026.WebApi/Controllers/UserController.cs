using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
       
        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 2)]
        public ActionResult<List<User>> GetAllAsync()
        {
            return Ok(_userService.GetUsersQueryable());
        }

        [HttpPut]
        public async Task<ActionResult<User>> UpdateUserAsync(UpdateUserRequest updateUser)
        {
            var user = await _userService.UpdateUserAsync(updateUser);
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
