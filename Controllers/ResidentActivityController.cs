using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResidentActivityController : ControllerBase
    {
        private readonly ResidentActivityRepository _repo;

        public ResidentActivityController(ResidentActivityRepository repo)
        {
            _repo = repo;
        }

        // ✅ FIXED: This is ACTIVITY, not summary
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetActivity(int userId)
        {
            var result = await _repo.GetActivity(userId);
            return Ok(result);
        }
    }
}