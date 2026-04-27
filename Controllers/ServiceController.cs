using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace DailyVisitorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ServiceController : ControllerBase
    {
        private readonly ServiceRepository _repo;

        public ServiceController(ServiceRepository repo)
        {
            _repo = repo;
        }

        // CREATE SERVICE
        [HttpPost]
        public async Task<IActionResult> Create(ServiceDto dto)
        {
            var result = await _repo.Create(dto);
            return Ok(new { message = "Service created", result });
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAll();
            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _repo.GetById(id);
            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ServiceDto dto)
        {
            var result = await _repo.Update(id, dto);
            return Ok(new { message = "Updated", result });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.Delete(id);
            return Ok(new { message = "Deleted", result });
        }
    }
}