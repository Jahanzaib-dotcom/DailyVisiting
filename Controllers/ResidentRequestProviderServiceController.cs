using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResidentRequestProviderServiceController : ControllerBase
    {
        private readonly ResidentRequestProviderServiceRepository _repo;

        public ResidentRequestProviderServiceController(ResidentRequestProviderServiceRepository repo)
        {
            _repo = repo;
        }

        // CREATE REQUEST
        [HttpPost]
        
        public async Task<IActionResult> Create([FromBody] ResidentRequestProviderServiceDto dto)
        {
            var result = await _repo.Create(dto);
            return Ok(new
            {
                message = "Request created successfully",
                result
            });
        }

        // GET ALL REQUESTS (admin/debug)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAll();
            return Ok(result);
        }

        // GET REQUESTS BY USER (resident dashboard)
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var result = await _repo.GetByUser(userId);
            return Ok(result);
        }

        // UPDATE STATUS (provider action)
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var result = await _repo.UpdateStatus(id, status);
            return Ok(new
            {
                message = "Status updated successfully",
                result
            });
        }

        // DELETE REQUEST
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.Delete(id);
            return Ok(new
            {
                message = "Request deleted",
                result
            });
        }
    }
}