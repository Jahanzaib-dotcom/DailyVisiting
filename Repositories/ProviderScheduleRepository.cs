using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;

namespace DailyVisitorAPI.Repositories
{
    public class ProviderScheduleRepository
    {
        private readonly SqlConnectionFactory _db;

        public ProviderScheduleRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        public async Task<IEnumerable<ServiceProviderJobDto>> GetActiveJobsByProvider(int providerId)
        {
            using var conn = _db.CreateConnection();

            var sql = @"
SELECT
    rs.subscription_id AS SubscriptionId,
    rs.resident_id AS ResidentId,
    rs.provider_service_shift_id AS ProviderServiceShiftId,

    rs.fee_amount AS FeeAmount,
    rs.subscription_date AS SubscriptionDate,
    rs.subscription_time AS SubscriptionTime,

    rs.slot_start AS SlotStart,
    rs.slot_end AS SlotEnd,

    rs.subscription_type AS SubscriptionType,
    rs.status AS Status,

    ps.provider_id AS ProviderId,
    ps.service_id AS ServiceId,

    s.service_name AS ServiceName,

    u.user_name AS ResidentName,

    a.city AS City,
    a.area AS Area,

    pu.user_name AS ProviderName

FROM ResidentSubscribeProviderService rs

INNER JOIN ProvideServiceWithShift ps
    ON rs.provider_service_shift_id = ps.provider_service_shift_id

INNER JOIN Service s
    ON ps.service_id = s.service_id

-- 👇 RESIDENT JOIN
INNER JOIN User u
    ON rs.resident_id = u.user_id

-- 👇 ADDRESS JOIN
LEFT JOIN Address a
    ON a.user_id = u.user_id

-- 👇 PROVIDER JOIN
INNER JOIN ServiceProvider sp
    ON ps.provider_id = sp.provider_id

INNER JOIN User pu
    ON sp.user_id = pu.user_id

WHERE ps.provider_id = @providerId
AND rs.status = 'ACTIVE';
";

            return await conn.QueryAsync<ServiceProviderJobDto>(sql, new { providerId });
        }


        public async Task<IEnumerable<ProviderScheduleDto>> GetProviderSchedule(int providerId)
        {
            using var conn = _db.CreateConnection();

            var sql = @"
  SELECT 
                    s.subscription_id AS SubscriptionId,
                    u.user_name AS ResidentName,
                    srv.service_name AS ServiceName,

                    DATE_FORMAT(s.slot_start, '%H:%i') AS SlotStart,
                    DATE_FORMAT(s.slot_end, '%H:%i') AS SlotEnd,

                    a.city AS City,
                    a.area AS Area,

                    s.fee_amount AS FeeAmount,
                    s.status AS Status,

                    (
                        SELECT COUNT(*)
                        FROM Attendance att
                        WHERE att.subscription_id = s.subscription_id
                        AND att.status = 'PRESENT'
                    ) AS ServiceDays,

                    (
                        SELECT COUNT(*)
                        FROM Attendance att
                        WHERE att.subscription_id = s.subscription_id
                        AND (att.is_leave = 1 OR att.status = 'ABSENT')
                    ) AS LeaveDays

                FROM ResidentSubscribeProviderService s

                JOIN User u 
                    ON u.user_id = s.resident_id

                JOIN ProvideServiceWithShift ps 
                    ON ps.provider_service_shift_id = s.provider_service_shift_id

                JOIN Service srv 
                    ON srv.service_id = ps.service_id

                LEFT JOIN Address a 
                    ON a.user_id = u.user_id

                WHERE ps.provider_id = @providerId

                ORDER BY s.subscription_date DESC;";

            return await conn.QueryAsync<ProviderScheduleDto>(sql, new { providerId });
        }
        public async Task<IEnumerable<MapJobDto>> GetMapJobs(int providerId)
        {
            using var conn = _db.CreateConnection();

            var sql = @"
SELECT
    rs.subscription_id AS SubscriptionId,
    u.user_name AS ResidentName,

    a.latitude AS Latitude,   -- FIXED
    a.longitude AS Longitude, -- FIXED

    a.city AS City,
    a.area AS Area,

    rs.status AS Status

FROM ResidentSubscribeProviderService rs

INNER JOIN ProvideServiceWithShift ps
    ON rs.provider_service_shift_id = ps.provider_service_shift_id

INNER JOIN User u
    ON rs.resident_id = u.user_id

LEFT JOIN Address a
    ON a.user_id = u.user_id

WHERE ps.provider_id = @providerId
AND rs.status = 'ACTIVE';
    ";

            var jobs = (await conn.QueryAsync<MapJobDto>(sql, new { providerId })).ToList();

            foreach (var job in jobs)
            {
                Console.WriteLine($"📍 MapJob: {job.ResidentName}, Lat: {job.Latitude}, Lng: {job.Longitude}");
            }

            if (jobs.Count > 0)
                jobs[0].Status = "CURRENT";

            if (jobs.Count > 1)
                jobs[1].Status = "NEXT";

            return jobs;
        }
    }
}