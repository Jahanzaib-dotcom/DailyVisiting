using Dapper;
using DailyVisitorAPI.DTOs;
using DailyVisitorAPI.Data;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class AttendanceRepository
    {
        private readonly SqlConnectionFactory _db;

        public AttendanceRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        public async Task<int> Create(AttendanceCreateDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO Attendance
                (subscription_id, day, date,
                 arrival_time, departure_time,
                 fee_amount, fee_status,
                 is_leave, leave_taken_by, status)
                VALUES
                (@SubscriptionId, @Day, @Date,
                 @ArrivalTime, @DepartureTime,
                 @FeeAmount, @FeeStatus,
                 @IsLeave, @LeaveTakenBy, @Status);
            ";

            return await conn.ExecuteAsync(query, new
            {
                dto.SubscriptionId,
                dto.Day,
                dto.Date,
                ArrivalTime = TimeSpan.Parse(dto.ArrivalTime),
                DepartureTime = TimeSpan.Parse(dto.DepartureTime),
                dto.FeeAmount,
                dto.FeeStatus,
                dto.IsLeave,
                dto.LeaveTakenBy,
                dto.Status
            });
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

         string query = @"SELECT 
        attendance_id AS AttendanceId,
        subscription_id AS SubscriptionId,
        day AS Day,
        date AS Date,
        arrival_time AS ArrivalTime,
        departure_time AS DepartureTime,
        fee_amount AS FeeAmount,
        fee_status AS FeeStatus,
        is_leave AS IsLeave,
        leave_taken_by AS LeaveTakenBy,
        status AS Status
    FROM Attendance

";

           return await conn.QueryAsync<AttendanceResponseDto>(query);
        }

     public async Task<IEnumerable<AttendanceResponseDto>> GetBySubscriptionId(int id)
{
    using var conn = _db.CreateConnection();

    string query = @"SELECT 
        attendance_id AS AttendanceId,
        subscription_id AS SubscriptionId,
        day AS Day,
        date AS Date,
        arrival_time AS ArrivalTime,
        departure_time AS DepartureTime,
        fee_amount AS FeeAmount,
        fee_status AS FeeStatus,
        is_leave AS IsLeave,
        leave_taken_by AS LeaveTakenBy,
        status AS Status
    FROM Attendance
    WHERE subscription_id = @Id";

    var result = await conn.QueryAsync<AttendanceResponseDto>(query, new { Id = id });

    return result.ToList(); // ✅ always returns [] instead of null
}
    }
}