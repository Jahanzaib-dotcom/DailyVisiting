using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;
using System.Data;
using System.Text.Json;

namespace DailyVisitorAPI.Repositories
{
    public class SubscriptionRepository
    {
        private readonly SqlConnectionFactory _db;

        public SubscriptionRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // =========================
        // CREATE SUBSCRIPTION
        // =========================
        public async Task<int> Create(SubscriptionDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO ResidentSubscribeProviderService
                (resident_id, provider_service_shift_id, fee_amount,
                 subscription_date, subscription_time,
                 subscription_days, slot_start, slot_end,
                 subscription_type, service_data)
                VALUES
                (@ResidentId, @ProviderServiceShiftId, @FeeAmount,
                 @SubscriptionDate, @SubscriptionTime,
                 @SubscriptionDays, @SlotStart, @SlotEnd,
                 @SubscriptionType, @ServiceData);
            ";

            return await conn.ExecuteAsync(query, new
            {
                dto.ResidentId,
                dto.ProviderServiceShiftId,
                dto.FeeAmount,

                SubscriptionDate = DateTime.Now.Date,
                SubscriptionTime = DateTime.Now.TimeOfDay,

                // JSON → checkbox days
                SubscriptionDays = JsonSerializer.Serialize(dto.SubscriptionDays),

                SlotStart = TimeSpan.Parse(dto.SlotStart),
                SlotEnd = TimeSpan.Parse(dto.SlotEnd),

                dto.SubscriptionType,

                // JSON → milk/newspaper/garbage details
                ServiceData = JsonSerializer.Serialize(dto.ServiceData)
            });
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryAsync(@"
                SELECT * 
                FROM ResidentSubscribeProviderService;
            ");
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<dynamic> GetById(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync(@"
                SELECT * 
                FROM ResidentSubscribeProviderService 
                WHERE subscription_id = @Id
            ", new { Id = id });
        }

        // =========================
        // GET BY RESIDENT
        // =========================
        public async Task<IEnumerable<dynamic>> GetByResident(int residentId)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryAsync(@"
                SELECT * 
                FROM ResidentSubscribeProviderService 
                WHERE resident_id = @ResidentId
            ", new { ResidentId = residentId });
        }

        // =========================
        // UPDATE STATUS
        // =========================
        public async Task<int> UpdateStatus(int id, string status)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.ExecuteAsync(@"
                UPDATE ResidentSubscribeProviderService 
                SET status = @Status 
                WHERE subscription_id = @Id
            ", new { Id = id, Status = status });
        }

        // =========================
        // DELETE
        // =========================
        public async Task<int> Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.ExecuteAsync(@"
                DELETE FROM ResidentSubscribeProviderService 
                WHERE subscription_id = @Id
            ", new { Id = id });
        }

        // =========================
        // UI RESPONSE (JOINED)
        // =========================
        public async Task<IEnumerable<SubscriptionUiDto>> GetByResidentForUi(int residentId)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                SELECT 
                    rss.subscription_id,
                    s.service_name,
                    u.user_name AS provider_name,
                    rss.subscription_days,
                    rss.slot_start,
                    rss.slot_end,
                    rss.status,
                    rss.service_data
                FROM ResidentSubscribeProviderService rss
                JOIN ProvideServiceWithShift pss 
                    ON rss.provider_service_shift_id = pss.provider_service_shift_id
                JOIN Service s 
                    ON pss.service_id = s.service_id
                JOIN ServiceProvider sp 
                    ON pss.provider_id = sp.provider_id
                JOIN User u 
                    ON sp.user_id = u.user_id
                WHERE rss.resident_id = @ResidentId;
            ";

            var data = await conn.QueryAsync(query, new { ResidentId = residentId });

            return data.Select(x => new SubscriptionUiDto
            {
                SubscriptionId = x.subscription_id,
                ServiceName = x.service_name,
                ProviderName = x.provider_name,

                VisitTime = DateTime.Today
                    .Add((TimeSpan)x.slot_start)
                    .ToString("hh:mm tt"),

                SubscriptionDays = x.subscription_days,
                Status = x.status,

                // optional for UI debugging
                ServiceData = x.service_data
            });
        }
    }
}