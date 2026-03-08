namespace Server.Models;

public class TicketAnswer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // Это поле ответ сапорта
    public string Answer { get; set; }
    public string SupportName { get; set; }
    public DateTime AnswerTime { get; set; }
    
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; }
}