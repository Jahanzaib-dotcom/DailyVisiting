using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceProviderController : ControllerBase
    {
        private readonly ServiceProviderRepository _repo;

        public ServiceProviderController(ServiceProviderRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int userId, int radiusKm)
        {
            return Ok(await _repo.Create(userId, radiusKm));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            return Ok(await _repo.GetByUserId(userId));
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> Update(int userId, int radiusKm)
        {
            return Ok(await _repo.UpdateRadius(userId, radiusKm));
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(int userId)
        {
            return Ok(await _repo.Delete(userId));
        }
    }
}