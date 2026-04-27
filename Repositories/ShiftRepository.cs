using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class ShiftRepository
    {
        private readonly SqlConnectionFactory _db;

        public ShiftRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE SHIFT
        public async Task<int> Create(ShiftDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO Shift (shift_name, start_time, end_time)
                VALUES (@ShiftName, @StartTime, @EndTime);
            ";

            return await conn.ExecuteAsync(query, dto);
        }

        // GET ALL
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryAsync("SELECT * FROM Shift;");
        }

        // GET BY ID
        public async Task<dynamic> GetById(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync(
                "SELECT * FROM Shift WHERE shift_id = @Id",
                new { Id = id });
        }

        // UPDATE
        public async Task<int> Update(int id, ShiftDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                UPDATE Shift
                SET shift_name = @ShiftName,
                    start_time = @StartTime,
                    end_time = @EndTime
                WHERE shift_id = @Id;
            ";

            return await conn.ExecuteAsync(query, new
            {
                Id = id,
                dto.ShiftName,
                dto.StartTime,
                dto.EndTime
            });
        }

        // DELETE
        public async Task<int> Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.ExecuteAsync(
                "DELETE FROM Shift WHERE shift_id = @Id",
                new { Id = id });
        }
    }
}