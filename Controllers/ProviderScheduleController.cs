using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProviderScheduleController : ControllerBase
    {
        private readonly ProviderScheduleRepository _repo;

        public ProviderScheduleController(ProviderScheduleRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("active-jobs/{providerId}")]
        public async Task<IActionResult> GetActiveJobs(int providerId)
        {
            if (providerId <= 0)
                return BadRequest("Invalid providerId");

            var result = await _repo.GetActiveJobsByProvider(providerId);

            return Ok(result);
        }
        [HttpGet("schedule/{providerId}")]
        public async Task<IActionResult> GetSchedule(int providerId)
        {
            var result = await _repo.GetProviderSchedule(providerId);
            return Ok(result);
        }
        [HttpGet("map-jobs/{providerId}")]
        public async Task<IActionResult> GetMapJobs(int providerId)
        {
            if (providerId <= 0)
                return BadRequest("Invalid providerId");

            try
            {
                var result = await _repo.GetMapJobs(providerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}