public class SubscriptionResponseDto
{
    public int SubscriptionId { get; set; }
    public int ResidentId { get; set; }
    public int ProviderServiceShiftId { get; set; }

    public decimal FeeAmount { get; set; }

    public DateTime SubscriptionDate { get; set; }
    public TimeSpan SubscriptionTime { get; set; }

    public string SubscriptionDays { get; set; }   // JSON string
    public string SlotStart { get; set; }
    public string SlotEnd { get; set; }

    public string SubscriptionType { get; set; }
    public string Status { get; set; }

    public string ServiceData { get; set; } // JSON string
}