namespace DailyVisitorAPI.DTOs
{
    public class ResidentActivityDto
    {
        public int Id { get; set; }
        public string Type { get; set; }   // "REQUEST" or "SUBSCRIPTION"

        public string Title { get; set; }  // service name
        public string Status { get; set; }

        public string Date { get; set; }
        public string Time { get; set; }
    }
}