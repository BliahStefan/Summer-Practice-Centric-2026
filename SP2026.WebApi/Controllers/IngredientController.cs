using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredientController : Controller
    {
        private readonly IIngredientService _ingredientService;

        public IngredientController(IIngredientService ingredientService)
        {
            _ingredientService = ingredientService;
        }

        [HttpGet]
        public async Task<ActionResult<List<IngredientResponse>>> GetAllIngredients()
        {
            var intredients =  await _ingredientService.GetIngredientsAsync();
            return Ok(intredients);
        }
    }
}
