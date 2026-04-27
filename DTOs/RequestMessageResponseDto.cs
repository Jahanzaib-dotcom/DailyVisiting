namespace DailyVisitorAPI.DTOs
{
    public class RequestMessageResponseDto
    {
        public int MessageId { get; set; }
        public int RequestId { get; set; }
        public string Message { get; set; }
        public int MessageBy { get; set; }

        public string SenderRole { get; set; }   // USER / PROVIDER
        public DateTime MessageDateTime { get; set; }
    }
}