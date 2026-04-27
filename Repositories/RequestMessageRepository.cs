using Dapper;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.DTOs;
using System.Data;

namespace DailyVisitorAPI.Repositories
{
    public class RequestMessageRepository
    {
        private readonly SqlConnectionFactory _db;

        public RequestMessageRepository(SqlConnectionFactory db)
        {
            _db = db;
        }

        // SEND MESSAGE
        public async Task<int> SendMessage(RequestMessageDto dto)
        {
            using IDbConnection conn = _db.CreateConnection();

            string query = @"
                INSERT INTO RequestMessages
                (request_id, message, message_by)
                VALUES
                (@RequestId, @Message, @MessageBy);
            ";

            return await conn.ExecuteAsync(query, dto);
        }

        // GET CHAT BY REQUEST ID
        public async Task<IEnumerable<RequestMessageResponseDto>> GetByRequest(int requestId)
        {
            using IDbConnection conn = _db.CreateConnection();

            // STEP 1: GET REQUEST INFO
            string requestQuery = @"
                SELECT user_id, provider_service_shift_id
                FROM ResidentRequestProviderService
                WHERE request_id = @RequestId;
            ";

            var request = await conn.QueryFirstOrDefaultAsync(requestQuery, new { RequestId = requestId });

            if (request == null)
                return new List<RequestMessageResponseDto>();

            // STEP 2: GET MESSAGES
            string msgQuery = @"
                SELECT message_id, request_id, message, message_by, message_datetime
                FROM RequestMessages
                WHERE request_id = @RequestId
                ORDER BY message_datetime ASC;
            ";

            var messages = await conn.QueryAsync(msgQuery, new { RequestId = requestId });

            // STEP 3: ROLE DETECTION
            var result = new List<RequestMessageResponseDto>();

            foreach (var msg in messages)
            {
                string role = (msg.message_by == request.user_id)
                    ? "USER"
                    : "PROVIDER";

                result.Add(new RequestMessageResponseDto
                {
                    MessageId = msg.message_id,
                    RequestId = msg.request_id,
                    Message = msg.message,
                    MessageBy = msg.message_by,
                    SenderRole = role,
                    MessageDateTime = msg.message_datetime
                });
            }

            return result;
        }
    }
}