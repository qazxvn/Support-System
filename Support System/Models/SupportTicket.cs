namespace Support_System.Models;

public class SupportTicket
{
    public Guid Id { get; set; }
    public string TicketName { get; set; }
    public string TicketContent { get; set; }
    public string SenderName { get; set; }
    public DateTime CreateTime { get; set; }
}