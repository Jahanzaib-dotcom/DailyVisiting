namespace DailyVisitorAPI.DTOs
{
    public class ServiceProviderJobDto
    {
        public int SubscriptionId { get; set; }
        public int ResidentId { get; set; }
        public int ProviderServiceShiftId { get; set; }

        public decimal? FeeAmount { get; set; }

        public DateTime? SubscriptionDate { get; set; }
        public TimeSpan? SubscriptionTime { get; set; }

        public TimeSpan? SlotStart { get; set; }
        public TimeSpan? SlotEnd { get; set; }

        public string? SubscriptionType { get; set; }
        public string? Status { get; set; }

        public string? ServiceData { get; set; }
        public string? SubscriptionDays { get; set; }

        public int ProviderId { get; set; }
        public int ServiceId { get; set; }

        public string? ServiceName { get; set; }

        public TimeSpan? ShiftStart { get; set; }
        public TimeSpan? ShiftEnd { get; set; }

        // ✅ ADDED FOR UI
        public string? ResidentName { get; set; }
        public string? City { get; set; }
        public string? Area { get; set; }
        public string? ProviderName { get; set; }
    }
}