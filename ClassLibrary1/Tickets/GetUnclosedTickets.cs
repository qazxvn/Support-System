namespace ClassLibrary1.Tickets;

public record GetUnclosedTickets(Guid Id, 
    string TicketName, 
    string TicketContent, 
    string SenderName, 
    DateTime CreateTime
    );