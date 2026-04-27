public class ResidentServiceSummaryDto
{
    public int SubscriptionId { get; set; }

    public string ResidentName { get; set; }
    public string ResidentAddress { get; set; }

    public int ServiceDays { get; set; }
    public int LeaveDays { get; set; }

    public string Status { get; set; }   // ✅ ADD THIS

    public bool IsActive { get; set; }
}