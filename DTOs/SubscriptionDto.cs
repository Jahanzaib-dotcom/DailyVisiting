public class SubscriptionDto
{
    public int ResidentId { get; set; }
    public int ProviderServiceShiftId { get; set; }

    public decimal FeeAmount { get; set; }

    public string SubscriptionType { get; set; }

    public List<string> SubscriptionDays { get; set; }

    public string SlotStart { get; set; }
    public string SlotEnd { get; set; }

    // JSON object (Milk/Newspaper/Garbage details)
   public string ServiceData { get; set; }
}