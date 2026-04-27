using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionController : ControllerBase
    {
        private readonly SubscriptionRepository _repo;

        public SubscriptionController(SubscriptionRepository repo)
        {
            _repo = repo;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(SubscriptionDto dto)
        {
            var result = await _repo.Create(dto);
            return Ok(new { message = "Subscription created", result });
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAll());
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _repo.GetById(id));
        }

        // GET BY RESIDENT
        [HttpGet("resident/{residentId}")]
        public async Task<IActionResult> GetByResident(int residentId)
        {
              var result = await _repo.GetByResident(residentId);
            return Ok(result);
        }

        // UPDATE STATUS
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var result = await _repo.UpdateStatus(id, status);
            return Ok(new { message = "Status updated", result });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.Delete(id);
            return Ok(new { message = "Deleted", result });
        }
        // GET BY RESIDENT FOR UI
        [HttpGet("resident/{residentId}/ui")]
public async Task<IActionResult> GetByResidentForUi(int residentId)
{
    var result = await _repo.GetByResidentForUi(residentId);
    return Ok(result);
}

    }}