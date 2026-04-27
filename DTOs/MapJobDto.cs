public class MapJobDto
{
    public int SubscriptionId { get; set; }
    public string ResidentName { get; set; }

    public double? Latitude { get; set; }   // FIXED (nullable)
    public double? Longitude { get; set; }  // FIXED (nullable)

    public string City { get; set; }
    public string Area { get; set; }

    public string StartTime { get; set; }
    public string Status { get; set; }
}