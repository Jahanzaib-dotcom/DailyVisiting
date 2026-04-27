using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly AddressRepository _repo;

        public AddressController(AddressRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int userId, decimal latitude, decimal longitude,
            string country, string province, string city, string area, string locationType)
        {
            return Ok(await _repo.Create(userId, latitude, longitude, country, province, city, area, locationType));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _repo.GetById(id));
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            return Ok(await _repo.GetByUser(userId));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, decimal latitude, decimal longitude,
            string country, string province, string city, string area, string locationType)
        {
            return Ok(await _repo.Update(id, latitude, longitude, country, province, city, area, locationType));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _repo.Delete(id));
        }
    }
}