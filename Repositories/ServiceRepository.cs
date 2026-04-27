using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class ServiceRepository
    {
        private readonly SqlConnectionFactory _db;

        public ServiceRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE SERVICE
        public async Task<int> Create(ServiceDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO Service (service_name, description)
                VALUES (@ServiceName, @Description);
            ";

            return await conn.ExecuteAsync(query, dto);
        }

        // GET ALL SERVICES
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryAsync("SELECT * FROM Service;");
        }

        // GET BY ID
        public async Task<dynamic> GetById(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync(
                "SELECT * FROM Service WHERE service_id = @Id",
                new { Id = id });
        }

        // UPDATE
        public async Task<int> Update(int id, ServiceDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                UPDATE Service 
                SET service_name = @ServiceName,
                    description = @Description
                WHERE service_id = @Id;
            ";

            return await conn.ExecuteAsync(query, new
            {
                Id = id,
                dto.ServiceName,
                dto.Description
            });
        }

        // DELETE
        public async Task<int> Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.ExecuteAsync(
                "DELETE FROM Service WHERE service_id = @Id",
                new { Id = id });
        }
    }
    
}