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

    public class RecipeController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        public RecipeController(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        //[HttpGet]
        //[EnableQuery(MaxExpansionDepth = 2)]
        //[AllowAnonymous]
        //public IQueryable<RecipeListDTO> GetAll()
        //{
        //    return _recipeService.GetAllRecipesQueryable();
        //}


        [HttpGet]
        [AllowAnonymous]
        public ActionResult GetAll(ODataQueryOptions<RecipeListDTO> options)
        {
            var baseQuery = _recipeService.GetAllRecipesQueryable();

            IQueryable countQuery = baseQuery;
            if (options.Filter != null)
            {
                countQuery = options.Filter.ApplyTo(baseQuery, new ODataQuerySettings());
            }
            var total = countQuery.Cast<object>().Count();

            var pagedResult = options.ApplyTo(baseQuery);
            var items = pagedResult.Cast<object>().ToList();

            return Ok(new { items, total });
        }


        //[HttpGet("paged")]
        //[AllowAnonymous]
        //public async Task<ActionResult> GetPagedAsync([FromQuery] int skip = 0, [FromQuery] int top = 6)
        //{
        //    var items = _recipeService.GetAllRecipesQueryable()
        //        .OrderByDescending(r => r.CreatedAt)
        //        .Skip(skip)
        //        .Take(top)
        //        .ToList();

        //    var total = _recipeService.GetAllRecipesQueryable().Count();

        //    return Ok(new { items, total });
        //}

        [HttpGet("{id}")]
        public async Task<ActionResult<RecipeDetailDTO?>> GetByIdAsync(Guid id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);
            if(recipe == null) 
            {
                return NotFound($"Recipe with id {id} does not exist");
            }
            return Ok(recipe);
        }
        [Authorize(Policy = "RequireAdminRole")]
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