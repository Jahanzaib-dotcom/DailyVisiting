using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Repositories
{
    public class ResidentActivityRepository
    {
        private readonly SqlConnectionFactory _db;

        public ResidentActivityRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // ✅ ACTIVITY LIST (FIXED)
        public async Task<IEnumerable<ResidentActivityDto>> GetActivity(int userId)
        {
            using var connection = _db.CreateConnection();

            var query = @"
            SELECT 
                a.attendance_id AS Id,
                'ATTENDANCE' AS Type,
                s.service_name AS Title,
                a.status AS Status,
                DATE(a.date) AS Date,
                TIME(a.date) AS Time
            FROM Attendance a
            INNER JOIN ResidentSubscribeProviderService rsps 
                ON a.subscription_id = rsps.subscription_id
            INNER JOIN ProvideServiceWithShift ps 
                ON rsps.provider_service_shift_id = ps.provider_service_shift_id
            INNER JOIN Service s 
                ON ps.service_id = s.service_id
            WHERE rsps.resident_id = @UserId
            ORDER BY a.date DESC;
            ";

            var result = await connection.QueryAsync<ResidentActivityDto>(
                query,
                new { UserId = userId }
            );

            return result;
        }
    }
}