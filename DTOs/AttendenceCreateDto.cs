namespace DailyVisitorAPI.DTOs
{
    public class AttendanceCreateDto
    {
    public int SubscriptionId { get; set; }

    public string Day { get; set; }
    public DateTime Date { get; set; }

    public string ArrivalTime { get; set; }
    public string DepartureTime { get; set; }

    public decimal FeeAmount { get; set; }
    public string FeeStatus { get; set; }

    public bool IsLeave { get; set; }
    public string LeaveTakenBy { get; set; }

    public string Status { get; set; }

 }
}