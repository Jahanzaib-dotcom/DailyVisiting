using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Repositories
{
    public class ProviderServicesRepository
    {
        private readonly SqlConnectionFactory _db;

        public ProviderServicesRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // =========================
        // PROVIDER SERVICES
        // =========================
        public async Task<IEnumerable<ProviderServiceDto>> GetProviderServices(int providerId)
        {
            using var connection = _db.CreateConnection();

            var query = @"
            SELECT 
                rsps.subscription_id AS Id,
                u.user_name AS ResidentName,
                CONCAT(IFNULL(a.city,''), ', ', IFNULL(a.area,'')) AS ResidentAddress,
                TIME_FORMAT(rsps.slot_start, '%H:%i') AS VisitTime,
                s.service_name AS ServiceName,
                rsps.subscription_id AS SubscriptionId
            FROM ResidentSubscribeProviderService rsps
            INNER JOIN ProvideServiceWithShift ps 
                ON rsps.provider_service_shift_id = ps.provider_service_shift_id
            INNER JOIN User u 
                ON rsps.resident_id = u.user_id
            LEFT JOIN Address a 
                ON u.user_id = a.user_id
            INNER JOIN Service s 
                ON ps.service_id = s.service_id
            WHERE ps.provider_id = @ProviderId
              AND rsps.status = 'ACTIVE'
            ORDER BY rsps.slot_start ASC;
            ";

            return await connection.QueryAsync<ProviderServiceDto>(query, new { ProviderId = providerId });
        }

        // =========================
        // RESIDENT SUMMARY (SAFE)
        // =========================
        public async Task<ResidentServiceSummaryDto?> GetResidentSummary(int subscriptionId)
        {
            using var connection = _db.CreateConnection();

            var subscriptionQuery = @"
            SELECT 
                rsps.subscription_id AS SubscriptionId,
                u.user_name AS ResidentName,
                CONCAT(IFNULL(a.city,''), ' ', IFNULL(a.area,'')) AS ResidentAddress,
                rsps.status AS Status
            FROM ResidentSubscribeProviderService rsps
            INNER JOIN User u ON rsps.resident_id = u.user_id
            LEFT JOIN Address a ON a.user_id = u.user_id
            WHERE rsps.subscription_id = @SubscriptionId
            LIMIT 1;
            ";

            var subscription = await connection.QueryFirstOrDefaultAsync<ResidentServiceSummaryDto>(
                subscriptionQuery,
                new { SubscriptionId = subscriptionId }
            );

            if (subscription == null)
                return null;

            var attendanceQuery = @"
            SELECT status
            FROM Attendance
            WHERE subscription_id = @SubscriptionId;
            ";

            var attendance = await connection.QueryAsync<string>(
                attendanceQuery,
                new { SubscriptionId = subscriptionId }
            );

            var list = attendance.ToList();

            subscription.ServiceDays = list.Count(x => x == "Present");
            subscription.LeaveDays = list.Count(x => x == "Absent" || x == "OutOfStation");
            subscription.IsActive = subscription.Status == "ACTIVE";

            return subscription;
        }

        // =========================
        // CANCEL
        // =========================
        public async Task<bool> CancelSubscription(int subscriptionId)
        {
            using var connection = _db.CreateConnection();

            var query = @"
            UPDATE ResidentSubscribeProviderService
            SET status = 'CANCELLED'
            WHERE subscription_id = @SubscriptionId;
            ";

            var rows = await connection.ExecuteAsync(query, new { SubscriptionId = subscriptionId });

            return rows > 0;
        }
    }
}