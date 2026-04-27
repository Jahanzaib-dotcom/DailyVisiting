using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class ProvideServiceWithShiftRepository
    {
        private readonly SqlConnectionFactory _db;

        public ProvideServiceWithShiftRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE
        public async Task<int> Create(ProvideServiceWithShiftDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO ProvideServiceWithShift
                (service_begining_date, fee_amount, service_priority, provider_id, shift_id, service_id)
                VALUES
                (@ServiceBeginingDate, @FeeAmount, @ServicePriority, @ProviderId, @ShiftId, @ServiceId);
            ";

            return await conn.ExecuteAsync(query, dto);
        }

        // GET ALL
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                SELECT 
                    p.provider_service_shift_id,
                    p.service_begining_date,
                    p.fee_amount,
                    p.service_priority,
                    s.service_name,
                    sh.shift_name,
                    sp.provider_id
                FROM ProvideServiceWithShift p
                INNER JOIN Service s ON p.service_id = s.service_id
                INNER JOIN Shift sh ON p.shift_id = sh.shift_id
                INNER JOIN ServiceProvider sp ON p.provider_id = sp.provider_id;
            ";

            return await conn.QueryAsync(query);
        }

        // GET BY PROVIDER
        public async Task<IEnumerable<dynamic>> GetByProvider(int providerId)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                SELECT *
                FROM ProvideServiceWithShift
                WHERE provider_id = @ProviderId;
            ";

            return await conn.QueryAsync(query, new { ProviderId = providerId });
        }

        // DELETE
        public async Task<int> Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                DELETE FROM ProvideServiceWithShift
                WHERE provider_service_shift_id = @Id;
            ";

            return await conn.ExecuteAsync(query, new { Id = id });
        }
    }
}