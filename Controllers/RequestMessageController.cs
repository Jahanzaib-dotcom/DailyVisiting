using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestMessageController : ControllerBase
    {
        private readonly RequestMessageRepository _repo;

        public RequestMessageController(RequestMessageRepository repo)
        {
            _repo = repo;
        }

        // SEND MESSAGE
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] RequestMessageDto dto)
        {
            var result = await _repo.SendMessage(dto);

            return Ok(new
            {
                message = "Message sent successfully",
                result
            });
        }

        // GET CHAT BY REQUEST
        [HttpGet("{requestId}")]
        public async Task<IActionResult> GetChat(int requestId)
        {
            var result = await _repo.GetByRequest(requestId);

            return Ok(result);
        }
    }
}