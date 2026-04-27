public class AttendanceResponseDto
{
    public int AttendanceId { get; set; }
    public int SubscriptionId { get; set; }

    public string? Day { get; set; }
    public DateTime Date { get; set; }

   public TimeSpan ArrivalTime { get; set; }
public TimeSpan DepartureTime { get; set; }

    public decimal FeeAmount { get; set; }
    public string? FeeStatus { get; set; }

    public bool IsLeave { get; set; }
    public string? LeaveTakenBy { get; set; }

    public string Status { get; set; }
}