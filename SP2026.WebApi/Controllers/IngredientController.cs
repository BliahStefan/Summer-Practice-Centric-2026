using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;


namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IngredientController : Controller
    {
        private readonly IIngredientService _ingredientService;

        public IngredientController(IIngredientService ingredientService)
        {
            _ingredientService = ingredientService;
        }

        [HttpGet]
        [EnableQuery]
        public async Task<ActionResult<List<Ingredient>>> GetAllIngredientsAsync()
        {
            var ingredients =  await _ingredientService.GetIngredientsAsync();
            return Ok(ingredients);
        }

        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost]
        public async Task<ActionResult<Ingredient>> AddIngredientAsync(string ingredientName)
        {
            var ingredient = await _ingredientService.AddIngredientAsync(ingredientName);
            return Ok(ingredient);
        }

    }
}
