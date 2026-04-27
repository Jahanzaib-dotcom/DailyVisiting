using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceRepository _repo;

        public AttendanceController(AttendanceRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Create(AttendanceCreateDto dto)
        {
            var result = await _repo.Create(dto);
            return Ok(new { message = "Attendance created", result });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAll());
        }

       [HttpGet("{id}")]
public async Task<IActionResult> GetBySubscription(int id)
{
    try
    {
        var data = await _repo.GetBySubscriptionId(id);
        return Ok(data ?? new List<AttendanceResponseDto>());
    }
    catch (Exception ex)
    {
        return BadRequest(ex.Message); // 🔥 TEMP DEBUG
    }
}
    }
}