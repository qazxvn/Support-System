using Microsoft.AspNetCore.SignalR;

namespace Server.Hubs;

public interface IChatHub
{
    Task ReceiveTicket(string ticketName, string ticketContent, Guid id, string senderName, DateTime createTime);
    Task ReceiveSupportAnswer(string answeredTicketName, string answeredTicketContent, Guid id);
    Task ReceiveNewSupport(string supportName, string id);
}

public class ChatHub : Hub<IChatHub>
{
    //название роли используется в качестве названия группы для signalr
    public async Task DistributionUsersByTheirRights(string role, string email)
    {
        if (role == "Пользователь")
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, email);
        }
        else
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, role);
        }
    }
}