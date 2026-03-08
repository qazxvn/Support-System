namespace Support_System.ClientDto;

public class GetSupportAnswerDto
{
    public Guid Id { get; set; }
    public string SupportName { get; set; }
    public string TicketName { get; set; }
    public string TicketContent { get; set; }
}