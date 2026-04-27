using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.Repositories;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationRepository _repo;

        public NotificationController(NotificationRepository repo)
        {
            _repo = repo;
        }

        // =========================
        // GET NOTIFICATIONS
        // =========================
        // GET: api/notification/5/RESIDENT
        [HttpGet("{userId}/{role}")]
        public async Task<IActionResult> GetNotifications(int userId, string role)
        {
            try
            {
                var result = await _repo.GetByUser(userId, role.ToUpper());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // =========================
        // CREATE NOTIFICATION
        // =========================
        // POST: api/notification
        [HttpPost]
        public async Task<IActionResult> CreateNotification([FromBody] dynamic body)
        {
            try
            {
                if (body == null)
                    return BadRequest("Invalid request body");

                int receiverId = body.receiverId;
                string role = body.role;
                string message = body.message;
                string? type = body.type;

                await _repo.Create(receiverId, role, message, type);

                return Ok(new
                {
                    success = true,
                    message = "Notification created"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // =========================
        // MARK AS READ
        // =========================
        // PUT: api/notification/read/5
        [HttpPut("read/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            try
            {
                await _repo.MarkAsRead(id);

                return Ok(new
                {
                    success = true,
                    message = "Marked as read"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}