using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecipeController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        private readonly IValidator<CreateRecipeRequest> _createRecipeValidator; 
        public RecipeController(IRecipeService recipeService, IValidator<CreateRecipeRequest> createRecipeValidator)
        {
            _recipeService = recipeService;
            _createRecipeValidator = createRecipeValidator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<Recipe>>> GetAllAsync()
        {
            var recipes = await _recipeService.GetAllRecipesAsync();
            return Ok(recipes);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Recipe>> GetById(Guid id)
        {
            var recipe = await _recipeService.GetRecipeByIdAsync(id);
            if (recipe == null) return NotFound();
            return Ok(recipe);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<Recipe>>> GetByUserIdAsync(Guid userId)
        {
            var recipes = await _recipeService.GetRecipeByUserIdAsync(userId);
            if (recipes is null)
            {
                return NotFound();
            }
            return Ok(recipes);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<List<Recipe>>> GetByCategoryAsync(int categoryId)
        {
            var recipes = await _recipeService.GetRecipeByCategoryAsync(categoryId);
            if (recipes is null)
            {
                return NotFound();
            }
            return Ok(recipes);
        }

        [HttpGet("difficulty/{difficultyId}")]
        public async Task<ActionResult<List<Recipe>>> GetByDifficultyAsync(int difficultyId)
        {
            var recipes = await _recipeService.GetRecipeByDifficultyAsync(difficultyId);
            if (recipes is null)
            {
                return NotFound();
            }
            return Ok(recipes);
        }

        [HttpGet("cooktime/{cookTime}")]
        public async Task<ActionResult<List<Recipe>>> GetByCookTimeAsync(int cookTime)
        {
            var recipes = await _recipeService.GetRecipeByCookTimeAsync(cookTime);
            if (recipes is null)
            {
                return NotFound();
            }
            return Ok(recipes);
        }

        [HttpPost("upload")]
        public async Task<ActionResult<bool>> UploadAsync([FromBody] CreateRecipeRequest createRecipe)
        {
            // de mutat validator in bussiness
            var validationResult = await _createRecipeValidator.ValidateAsync(createRecipe);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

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