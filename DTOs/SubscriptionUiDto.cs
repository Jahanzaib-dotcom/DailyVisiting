namespace DailyVisitorAPI.DTOs
{
    public class SubscriptionUiDto
    {
        public int SubscriptionId { get; set; }
        public string ServiceName { get; set; }
        public string ProviderName { get; set; }
        public string VisitTime { get; set; }
        public string SubscriptionDays { get; set; }
        public string Status { get; set; }
        public string ServiceData { get; set; }
    }
}