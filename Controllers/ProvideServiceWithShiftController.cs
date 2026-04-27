using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvideServiceWithShiftController : ControllerBase
    {
        private readonly ProvideServiceWithShiftRepository _repo;

        public ProvideServiceWithShiftController(ProvideServiceWithShiftRepository repo)
        {
            _repo = repo;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(ProvideServiceWithShiftDto dto)
        {
            var result = await _repo.Create(dto);
            return Ok(new { message = "Created successfully", result });
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAll();
            return Ok(result);
        }

        // GET BY PROVIDER
        [HttpGet("provider/{id}")]
        public async Task<IActionResult> GetByProvider(int id)
        {
            var result = await _repo.GetByProvider(id);
            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.Delete(id);
            return Ok(new { message = "Deleted successfully", result });
        }
    }
}