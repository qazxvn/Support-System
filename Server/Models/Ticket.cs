namespace Server.Models;

public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TicketContent { get; set; }
    public string TicketName { get; set; }
    public string SenderName { get; set; }
    public DateTime CreateTime { get; set; }
    
    //  если тикет закрыли то поле true если еще нет то false
    public bool IsAnswered { get; set; }
    
    public User User { get; set; }
    public string UserId { get; set; }
    
    public List<TicketAnswer> Answers { get; set; }
}