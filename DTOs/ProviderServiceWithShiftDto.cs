namespace DailyVisitorAPI.DTOs
{
    public class ProvideServiceWithShiftDto
    {
        public DateTime ServiceBeginingDate { get; set; }
        public decimal FeeAmount { get; set; }
        public int ServicePriority { get; set; }

        public int ProviderId { get; set; }
        public int ShiftId { get; set; }
        public int ServiceId { get; set; }
    }
}