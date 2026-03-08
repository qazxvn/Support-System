using Microsoft.AspNetCore.SignalR.Client;

namespace Support_System.Services;

public class SignalRService
{
    private readonly HubConnection _connection;

    public static SignalRService Instance { get; } = new SignalRService();

    public event Action<string, string, Guid, string, DateTime>? OnTicketReceived;
    public event Action<string, string, Guid>? OnSupportAnswerReceived;
    public event Action<string, string>? OnNewSupportReceived; 

    private SignalRService()
    {
        _connection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7065/chathub")
            .WithAutomaticReconnect()
            .Build();

        _connection.On<string, string, Guid, string, DateTime>("ReceiveTicket", (ticketName, ticketContent, id, senderName, createTime) =>
        {
            OnTicketReceived?.Invoke(ticketName, ticketContent, id, senderName, createTime);
        });

        _connection.On<string, string, Guid>("ReceiveSupportAnswer", (answeredTicketName, answeredTicketContent, id) =>
        {
            OnSupportAnswerReceived?.Invoke(answeredTicketName, answeredTicketContent, id);
        });

        _connection.On<string, string>("ReceiveNewSupport", (supportName, id) =>
        {
            OnNewSupportReceived?.Invoke(supportName, id);
        });
    }

    public async Task StartConnection()
    {
        if (_connection.State == HubConnectionState.Disconnected)
        {
            await _connection.StartAsync();
        }
    }

    public async Task SendRoleAsync(string role, string email)
    {
        await _connection.InvokeAsync("DistributionUsersByTheirRights", role, email);
    }
}