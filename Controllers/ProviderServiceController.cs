using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProviderServicesController : ControllerBase
    {
        private readonly ProviderServicesRepository _repo;

        public ProviderServicesController(ProviderServicesRepository repo)
        {
            _repo = repo;
        }

        // ✅ PROVIDER SERVICES
        [HttpGet("{providerId}")]
        public async Task<IActionResult> GetServices(int providerId)
        {
            var data = await _repo.GetProviderServices(providerId);
            return Ok(data);
        }

        // ✅ RESIDENT SUMMARY (FIXED SAFE)
        [HttpGet("resident-summary/{subscriptionId}")]
public async Task<IActionResult> GetResidentSummary(int subscriptionId)
{
    var result = await _repo.GetResidentSummary(subscriptionId);

    if (result == null)
    {
        return Ok(new ResidentServiceSummaryDto()); // 👈 SAFE FIX
    }

    return Ok(result);
}

        // ✅ CANCEL
        [HttpPost("cancel/{subscriptionId}")]
        public async Task<IActionResult> CancelSubscription(int subscriptionId)
        {
            var success = await _repo.CancelSubscription(subscriptionId);

            if (!success)
                return BadRequest(new { message = "Cancel failed or already cancelled" });

            return Ok(new { message = "Subscription cancelled successfully" });
        }
    }
}