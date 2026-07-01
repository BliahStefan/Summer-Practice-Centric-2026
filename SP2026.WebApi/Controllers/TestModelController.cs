using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestModelController : ControllerBase
    {
        private readonly ITestService _testService;
        public TestModelController(ITestService testService)
        {
            _testService = testService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _testService.GetAll();
            return Ok(models);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var model = await _testService.GetById(id);
            if (model == null)
                return NotFound();
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TestModel model)
        {
            await _testService.Create(model);
            return CreatedAtAction(nameof(Get), model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] TestModel model)
        {
            if (id != model.Id)
                return BadRequest();

            await _testService.Update(id, model);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _testService.Delete(id);
            return NoContent();
        }
    }
}
