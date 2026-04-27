using Dapper;
using DailyVisitorAPI.Data;
using System.Data;
using DailyVisitorAPI.DTOs;
    
namespace DailyVisitorAPI.Repositories
{
    public class ServiceProviderRepository
    {
        private readonly SqlConnectionFactory _db;

        public ServiceProviderRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE
        public async Task<int> Create(int userId, int radiusKm)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO ServiceProvider 
                (user_id, service_radius_km)
                VALUES (@UserId, @RadiusKm);
            ";

            return await conn.ExecuteAsync(query, new
            {
                UserId = userId,
                RadiusKm = radiusKm
            });
        }

        // GET ALL PROVIDERS
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                SELECT sp.provider_id, sp.user_id, sp.service_radius_km,
                       u.user_name, u.user_email, u.contact_no
                FROM ServiceProvider sp
                INNER JOIN User u ON sp.user_id = u.user_id;
            ";

            return await conn.QueryAsync(query);
        }

        // GET BY USER ID
        public async Task<dynamic> GetByUserId(int userId)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                SELECT * FROM ServiceProvider 
                WHERE user_id = @UserId;
            ";

            return await conn.QueryFirstOrDefaultAsync(query, new { UserId = userId });
        }

        // UPDATE RADIUS
        public async Task<int> UpdateRadius(int userId, int radiusKm)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                UPDATE ServiceProvider
                SET service_radius_km = @RadiusKm
                WHERE user_id = @UserId;
            ";

            return await conn.ExecuteAsync(query, new
            {
                UserId = userId,
                RadiusKm = radiusKm
            });
        }

        // DELETE
        public async Task<int> Delete(int userId)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"DELETE FROM ServiceProvider WHERE user_id = @UserId;";

            return await conn.ExecuteAsync(query, new { UserId = userId });
        }

        // =========================
        // NEARBY PROVIDERS (FIXED)
        // =========================
   public async Task<IEnumerable<ProviderDto>> GetNearbyProvidersByUser(
    int userId,
    int serviceId)
{
    using IDbConnection conn = _db.CreateConnection();

    string query = @"
WITH UserLocation AS (
    SELECT latitude, longitude
    FROM Address
    WHERE user_id = @UserId
    ORDER BY address_id DESC
    LIMIT 1
)

SELECT 
    ps.provider_service_shift_id,
    u.user_name AS provider_name,
    s.service_name,
    sh.shift_name,
    ps.fee_amount AS fee,
    sp.service_radius_km,

    (
        6371 * acos(
            cos(radians(ul.latitude)) *
            cos(radians(a.latitude)) *
            cos(radians(a.longitude) - radians(ul.longitude)) +
            sin(radians(ul.latitude)) *
            sin(radians(a.latitude))
        )
    ) AS distance

FROM ProvideServiceWithShift ps

INNER JOIN ServiceProvider sp 
    ON ps.provider_id = sp.provider_id

INNER JOIN User u 
    ON sp.user_id = u.user_id

INNER JOIN Service s 
    ON ps.service_id = s.service_id

INNER JOIN Shift sh 
    ON ps.shift_id = sh.shift_id

INNER JOIN Address a 
    ON a.user_id = u.user_id

CROSS JOIN UserLocation ul

WHERE ps.service_id = @ServiceId

HAVING distance <= sp.service_radius_km

ORDER BY distance ASC;
";

    return await conn.QueryAsync<ProviderDto>(query, new
    {
        UserId = userId,
        ServiceId = serviceId
    });
}       
    }
}   