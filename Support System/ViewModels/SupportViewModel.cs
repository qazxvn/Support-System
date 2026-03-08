using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;
using ClassLibrary1.Tickets;
using CommunityToolkit.Mvvm.Input;
using Support_System.Models;
using Support_System.Services;

namespace Support_System.ViewModels;

public class SupportViewModel : INotifyPropertyChanged
{
    private readonly HttpClientService _httpClientService;
    private readonly SignalRService _service;

    public ObservableCollection<SupportTicket> Tickets { get; } = new();

    private SupportTicket _ticket;
    public SupportTicket AnsweredTicket
    {
        get => _ticket;
        set
        {
            _ticket = value;
            OnPropertyChanged(nameof(AnsweredTicket));
        }
    }

    private string _answer;
    public string Answer
    {
        get => _answer;
        set
        {
            _answer = value;
            OnPropertyChanged(nameof(Answer));
        }
    }
    
    public AsyncRelayCommand AnswerCommand { get; }

    public SupportViewModel()
    {
        _httpClientService = HttpClientService.Service;
        _service = SignalRService.Instance;

        SignalRService.Instance.OnTicketReceived += AddNewTicket;

        AnswerCommand = new AsyncRelayCommand(CloseTicket);

        Task.Run(async () => await GetTickets());
    }

    private void AddNewTicket(string ticketName, string ticketContent, Guid id, string senderName, DateTime createTime)
    {
        App.Current.Dispatcher.BeginInvoke(() =>
        {
            Tickets.Add(new SupportTicket
            {
                Id = id,
                TicketContent = ticketContent,
                TicketName = ticketName,
                SenderName = senderName,
                CreateTime = createTime
            });
        });
    }
    
    private async Task CloseTicket()
    {
        try
        {
            var closeTicket = new CloseTicketDto(Answer, AnsweredTicket.Id, Current.Email);

            var response = await _httpClientService.Client.PostAsJsonAsync("api/support/CloseTicket", closeTicket);

            if(response.IsSuccessStatusCode)
            {
                Tickets.Remove(AnsweredTicket);
                System.Windows.MessageBox.Show("Тикет успешно закрыт!");
            }
            else
            {
                var errorText = await response.Content.ReadAsStringAsync();
                
                System.Windows.MessageBox.Show($"Ошибка {response.StatusCode}: {errorText}");
            }
        }
        catch(Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка {ex}");
        }
    }
    
    private async Task GetTickets()
    {
        try
        {
            var response = await _httpClientService.Client.GetAsync("api/support/GetTickets");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var tickets = JsonSerializer.Deserialize<List<GetUnclosedTickets>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                // изменить dto и добавить туда поле Id
                await App.Current.Dispatcher.BeginInvoke(() =>
                {
                    Tickets.Clear();
                    
                    foreach (var ticket in tickets)
                    {
                        Tickets.Add(new SupportTicket
                        {
                            Id = ticket.Id,
                            TicketName = ticket.TicketName,
                            TicketContent = ticket.TicketContent,
                            SenderName = ticket.SenderName,
                            CreateTime = ticket.CreateTime
                        });
                    }
                });
            }
            else
            {
                System.Windows.MessageBox.Show("Ошибка");
            }
        }
        catch(Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка {ex}");
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}