using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecipeController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        public RecipeController(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 2)]
        [AllowAnonymous]
        public ActionResult<List<RecipeListDTO>> GetAll()
        {
            var recipes = _recipeService.GetAllRecipesQueryable();
            return Ok(recipes);
        }

        [HttpGet("{id}")]
        [AllowAnonymous] //provisional
        public async Task<ActionResult<RecipeDetailDTO?>> GetByIdAsync(Guid id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);
            if(recipe == null) 
            {
                return NotFound($"Recipe with id {id} does not exist");
            }
            return Ok(recipe);
        }

        [HttpPost("upload")]
        public async Task<ActionResult<bool>> UploadAsync([FromBody] CreateRecipeRequest createRecipe)
        {
            var result = await _recipeService.UploadRecipeAsync(createRecipe);
            if (result is null)
            {
                return BadRequest("Failed to upload recipe.");
            }
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<ActionResult<bool>> EditAsync([FromBody] EditRecipeRequest editRecipe)
        {
            var result = await _recipeService.EditRecipeAsync(editRecipe);
            if (result is null)
            {
                return BadRequest("Failed to edit recipe.");
            }
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(Guid id)
        {
            var result = await _recipeService.DeleteRecipeAsync(id);
            if (!result)
            {
                return NotFound("Recipe not found.");
            }
            return Ok(result);
        }
    }
}