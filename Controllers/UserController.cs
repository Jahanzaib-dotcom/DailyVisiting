using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _repo;

        public UserController(UserRepository repo)
        {
            _repo = repo;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(string name, string email, string password, string gender, string contactNo, string role)
        {
            var result = await _repo.CreateUser(name, email, password, gender, contactNo, role);
            return Ok(result);
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAllUsers();
            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _repo.GetUserById(id);
            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, string name, string email, string password, string gender, string contactNo, string role)
        {
            var result = await _repo.UpdateUser(id, name, email, password, gender, contactNo, role);
            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.DeleteUser(id);
            return Ok(result);
        }
    }
}