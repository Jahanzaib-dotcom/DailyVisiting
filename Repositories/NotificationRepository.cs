using Dapper;
using DailyVisitorAPI.DTOs;
using DailyVisitorAPI.Data;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class NotificationRepository
    {
        private readonly SqlConnectionFactory _db;

        public NotificationRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE NOTIFICATION (NO MODEL)
        public async Task<int> Create(int receiverId, string role, string message, string? type)
        {
            var query = @"
                INSERT INTO Notifications 
                (ReceiverId, ReceiverRole, Message, Type, IsRead)
                VALUES (@receiverId, @role, @message, @type, 0)";

            using var conn = _db.CreateConnection();

            return await conn.ExecuteAsync(query, new
            {
                receiverId,
                role,
                message,
                type
            });
        }

        // GET NOTIFICATIONS
        public async Task<IEnumerable<dynamic>> GetByUser(int userId, string role)
        {
            var query = @"
                SELECT * FROM Notifications
                WHERE ReceiverId = @userId AND ReceiverRole = @role
                ORDER BY CreatedAt DESC";

            using var conn = _db.CreateConnection();

            return await conn.QueryAsync(query, new { userId, role });
        }

        // MARK AS READ
        public async Task<int> MarkAsRead(int id)
        {
            var query = @"UPDATE Notifications SET IsRead = 1 WHERE NotificationId = @id";

            using var conn = _db.CreateConnection();

            return await conn.ExecuteAsync(query, new { id });
        }
    }
}