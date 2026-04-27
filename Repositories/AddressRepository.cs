using Dapper;
using DailyVisitorAPI.Data;
using System.Data;
using DailyVisitorAPI.DTOs;
namespace DailyVisitorAPI.Repositories
{
    public class AddressRepository
    {
        private readonly SqlConnectionFactory _db;

        public AddressRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE
        public async Task<int> Create(int userId, decimal latitude, decimal longitude,
            string country, string province, string city, string area, string locationType)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"INSERT INTO Address 
            (user_id, latitude, longitude, country, province, city, area, location_type)
            VALUES 
            (@UserId, @Latitude, @Longitude, @Country, @Province, @City, @Area, @LocationType);";

            return await conn.ExecuteAsync(query, new
            {
                UserId = userId,
                Latitude = latitude,
                Longitude = longitude,
                Country = country,
                Province = province,
                City = city,
                Area = area,
                LocationType = locationType
            });
        }

        // GET ALL
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryAsync("SELECT * FROM Address;");
        }

        // GET BY ID
        public async Task<dynamic> GetById(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync(
                "SELECT * FROM Address WHERE address_id = @Id",
                new { Id = id });
        }

        // GET BY USER
        public async Task<IEnumerable<dynamic>> GetByUser(int userId)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryAsync(
                "SELECT * FROM Address WHERE user_id = @UserId",
                new { UserId = userId });
        }

        // UPDATE
        public async Task<int> Update(int id, decimal latitude, decimal longitude,
            string country, string province, string city, string area, string locationType)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"UPDATE Address SET
                latitude=@Latitude,
                longitude=@Longitude,
                country=@Country,
                province=@Province,
                city=@City,
                area=@Area,
                location_type=@LocationType
                WHERE address_id=@Id";

            return await conn.ExecuteAsync(query, new
            {
                Id = id,
                Latitude = latitude,
                Longitude = longitude,
                Country = country,
                Province = province,
                City = city,
                Area = area,
                LocationType = locationType
            });
        }

        // DELETE
        public async Task<int> Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.ExecuteAsync(
                "DELETE FROM Address WHERE address_id=@Id",
                new { Id = id });
        }
    }
}