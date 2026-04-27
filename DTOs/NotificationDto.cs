public class NotificationDto
{
    public int NotificationId { get; set; }
    public int ReceiverId { get; set; }
    public string ReceiverRole { get; set; }
    public string Message { get; set; }
    public string Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}