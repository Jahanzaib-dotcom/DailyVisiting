using Dapper;
using DailyVisitorAPI.Data;
using System.Data;
using DailyVisitorAPI.DTOs;
namespace DailyVisitorAPI.Repositories
{
    public class UserRepository
    {
        private readonly SqlConnectionFactory _db;

        public UserRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // CREATE
        public async Task<int> CreateUser(string name, string email, string password, string gender, string contactNo, string role)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = "INSERT INTO User (user_name, user_email, user_password, gender, contact_no, role) VALUES (@Name, @Email, @Password, @Gender, @ContactNo, @Role);";

            return await conn.ExecuteAsync(query, new { Name = name, Email = email, Password = password, Gender = gender, ContactNo = contactNo, Role = role });
        }

        public async Task<int> CreateUser(RegisterDto dto)
{
    using IDbConnection conn = _db.CreateConnection();

    string query = @"
        INSERT INTO User 
        (user_name, user_email, user_password, gender, contact_no, role)
        VALUES
        (@UserName, @UserEmail, @UserPassword, @Gender, @ContactNo, @Role);

        SELECT LAST_INSERT_ID();
    ";

    return await conn.ExecuteScalarAsync<int>(query, dto);
}

        // GET ALL
        public async Task<IEnumerable<dynamic>> GetAllUsers()
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = "SELECT * FROM User;";

            return await conn.QueryAsync(query);
        }

        // GET BY ID
        public async Task<dynamic> GetUserById(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = "SELECT * FROM User WHERE user_id = @Id;";

            return await conn.QueryFirstOrDefaultAsync(query, new { Id = id });
        }

        // UPDATE
        public async Task<int> UpdateUser(int id, string name, string email, string password, string gender, string contactNo, string role)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = "UPDATE User SET user_name=@Name, user_email=@Email, user_password=@Password, gender=@Gender, contact_no=@ContactNo, role=@Role WHERE user_id=@Id;";

            return await conn.ExecuteAsync(query, new { Id = id, Name = name, Email = email, Password = password, Gender = gender, ContactNo = contactNo, Role = role });
        }

        // DELETE
        public async Task<int> DeleteUser(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = "DELETE FROM User WHERE user_id=@Id;";

            return await conn.ExecuteAsync(query, new { Id = id });
        }
        public async Task<dynamic> Login(string email, string password)

       {
            using IDbConnection conn = _db.CreateConnection();

             string query = @"SELECT * FROM User  WHERE user_email = @Email AND user_password = @Password";


                return await conn.QueryFirstOrDefaultAsync(query, new {
                    Email = email,
                    Password = password
                });
            }
        }
}