using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.DTOs;
using DailyVisitorAPI.Repositories;
namespace DailyVisitorAPI.Controllers{

[ApiController]
[Route("api/[controller]")]
public class NearbyProviderController : ControllerBase
{
    private readonly ServiceProviderRepository _repo;

    public NearbyProviderController(ServiceProviderRepository repo)
    {
        _repo = repo;
    }

   [HttpGet("nearby/{userId}")]
public async Task<IActionResult> GetNearby(int userId, int serviceId)
{
    var result = await _repo.GetNearbyProvidersByUser(userId, serviceId);
    return Ok(result);
}

}
}