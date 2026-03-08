using System.ComponentModel.DataAnnotations;

namespace Server.ServerDto;

public class SendTicketDto
{
    [Required]
    public string TicketName { get; set; }
    
    [Required]
    public string TicketContent { get; set; }
    public string SenderEmail { get; set; }
}