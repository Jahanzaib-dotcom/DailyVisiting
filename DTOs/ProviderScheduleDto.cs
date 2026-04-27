namespace DailyVisitorAPI.DTOs
{
    public class ProviderScheduleDto
    {
        public int SubscriptionId { get; set; }

        public string ResidentName { get; set; }
        public string ServiceName { get; set; }

        public string SlotStart { get; set; }
        public string SlotEnd { get; set; }

        public string City { get; set; }
        public string Area { get; set; }

        public decimal FeeAmount { get; set; }

        public string Status { get; set; }

        // FIGMA REQUIREMENT FIELDS
        public int ServiceDays { get; set; }
        public int LeaveDays { get; set; }
    }
}