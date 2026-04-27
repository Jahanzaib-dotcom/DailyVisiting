using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class ResidentRequestProviderServiceRepository
    {
        private readonly SqlConnectionFactory _db;

        public ResidentRequestProviderServiceRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE REQUEST
     public async Task<int> Create(ResidentRequestProviderServiceDto dto)
{
    using IDbConnection conn = _db.CreateConnection();

    var now = DateTime.Now;

    Console.WriteLine("🔥 CREATE REQUEST CALLED");

    string checkDb = "SELECT DATABASE();";
    var dbName = await conn.ExecuteScalarAsync<string>(checkDb);
    Console.WriteLine("🔥 DB NAME: " + dbName);

    string query = @"
        INSERT INTO ResidentRequestProviderService
        (user_id, provider_service_shift_id, request_date, request_time, status)
        VALUES
        (@UserId, @ProviderServiceShiftId, @RequestDate, @RequestTime, 'PENDING');
    ";

    var rows = await conn.ExecuteAsync(query, new
    {
        dto.UserId,
        dto.ProviderServiceShiftId,
        RequestDate = now.Date,
        RequestTime = now.ToString("HH:mm:ss")
    });

    Console.WriteLine("🔥 ROWS AFFECTED: " + rows);

    return rows;
}

// GET ALL REQUESTS
public async Task<IEnumerable<dynamic>> GetAll()
{
    using IDbConnection conn = _db.CreateConnection();

    string query = @"
        SELECT 
            r.request_id AS request_id,
            r.user_id AS user_id,
            r.provider_service_shift_id AS provider_service_shift_id,
            r.request_date AS request_date,
            r.request_time AS request_time,
            r.status AS status,

            ps.fee_amount AS fee_amount,
            ps.service_begining_date AS service_begining_date,

            s.service_name AS service_name,
            sp.provider_id AS provider_id

        FROM ResidentRequestProviderService r

        INNER JOIN ProvideServiceWithShift ps 
            ON r.provider_service_shift_id = ps.provider_service_shift_id

        INNER JOIN Service s 
            ON ps.service_id = s.service_id

        INNER JOIN ServiceProvider sp 
            ON ps.provider_id = sp.provider_id;
    ";

    return await conn.QueryAsync(query);
}

        // GET BY USER (important for resident dashboard)
        public async Task<IEnumerable<dynamic>> GetByUser(int userId)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                SELECT *
                FROM ResidentRequestProviderService
                WHERE user_id = @UserId;
            ";

            return await conn.QueryAsync(query, new { UserId = userId });
        }

        // UPDATE STATUS (provider action)
        public async Task<int> UpdateStatus(int requestId, string status)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                UPDATE ResidentRequestProviderService
                SET status = @Status
                WHERE request_id = @RequestId;
            ";

            return await conn.ExecuteAsync(query, new { RequestId = requestId, Status = status });
        }

        // DELETE REQUEST
        public async Task<int> Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                DELETE FROM ResidentRequestProviderService
                WHERE request_id = @Id;
            ";

            return await conn.ExecuteAsync(query, new { Id = id });
        }
    }
}