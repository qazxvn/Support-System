using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using ClassLibrary1.Other;
using CommunityToolkit.Mvvm.Input;
using Support_System.ClientDto;
using Support_System.Models;
using Support_System.Services;

namespace Support_System.ViewModels;

public class UserViewModel : INotifyPropertyChanged
{
    private readonly HttpClientService _httpClientService;
    private readonly SignalRService _service;
    
    // тикеты юзера на которые он отправил и на них не ответили
    public ObservableCollection<Ticket> UserTickets { get; } = new();
    
    // тикеты на которые сапорты ответили
    public ObservableCollection<SupportAnswer> SupportAnswers { get; } = new();

    private string _ticketName;
    public string NewTicketName
    {
        get => _ticketName;
        set
        {
            _ticketName = value;
            OnPropertyChanged(nameof(NewTicketName));
        }
    }

    private string _ticketContent;
    public string NewTicketContent
    {
        get => _ticketContent;
        set
        {
            _ticketContent = value;
            OnPropertyChanged(nameof(NewTicketContent));
        }
    }
    
    public UserViewModel()
    {
        _httpClientService = HttpClientService.Service;
        _service = SignalRService.Instance;

        CreateTicketCommand = new AsyncRelayCommand(SendTicket);
        DeleteAnswerCommand = new AsyncRelayCommand<SupportAnswer>(ReadAnswer);
        
        SignalRService.Instance.OnSupportAnswerReceived += AddSupportAnswer;
        
        Task.Run(async () => await GetTicketsSentByUser());
        Task.Run(async () => await GetSupportAnswers());
    }

    public AsyncRelayCommand<SupportAnswer> DeleteAnswerCommand { get; }
    public AsyncRelayCommand CreateTicketCommand { get; }

    private async Task ReadAnswer(SupportAnswer answer)
    {
        try
        {
            var ticket = new ReadTicketDto(answer.Id);

            var response = await _httpClientService.Client.PostAsJsonAsync("api/regularUser/readTicket", ticket);

            if (response.IsSuccessStatusCode)
            {
                SupportAnswers.Remove(answer);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                System.Windows.MessageBox.Show($"Ошибка {errorMessage}");
            }
        }
        catch(Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка {ex}");
        }
    }

    private void AddSupportAnswer(string answeredTicketName, string answeredTicketContent, Guid id)
    {
        App.Current.Dispatcher.BeginInvoke(() =>
        {
            SupportAnswers.Add(new SupportAnswer
            {
                Id = id,
                AnsweredTicket = answeredTicketName,
                AnsweredTicketContent = answeredTicketContent
            });
        });
    }
    
    private async Task SendTicket()
    {
        try
        {
            var ticket = new SendTicketDto
            {
                TicketName = NewTicketName,
                TicketContent = NewTicketContent,
                SenderEmail = Current.Email
            };

            var response = await _httpClientService.Client.PostAsJsonAsync("api/regularUser/createticket", ticket);

            if (response.IsSuccessStatusCode)
            {
                await App.Current.Dispatcher.BeginInvoke(() =>
                {
                    UserTickets.Add(new Ticket
                    {
                        TicketName = NewTicketName,
                        TicketContent = NewTicketContent,
                    });
                });

                System.Windows.MessageBox.Show("Тикет отправлен.");
            }
            else
            {
                System.Windows.MessageBox.Show("Ошибка");
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка {ex}");
        }
    }
    
    private async Task GetTicketsSentByUser()
    {
        try
        {
            var response = await _httpClientService.Client.GetAsync($"api/regularUser/{Current.Email}/usertickets");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
            
                var tickets = JsonSerializer.Deserialize<List<TicketsSentByUserDto>>(json, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
                if(tickets is null) return;
                
                await App.Current.Dispatcher.BeginInvoke(() =>
                {
                    UserTickets.Clear();
                    
                    foreach (var ticket in tickets)
                    {
                        UserTickets.Add(new Ticket
                        {
                            TicketContent = ticket.TicketContent,
                            TicketName = ticket.TicketName
                        });
                    }
                });
            }
            else
            {
                System.Windows.MessageBox.Show("Ошибка");
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"{ex}");
        }
    }

    private async Task GetSupportAnswers()
    {
        try
        {
            var response = await _httpClientService.Client.GetAsync($"api/regularUser/{Current.Email}/GetSupportAnswer");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                
                // переделать Dto и xaml разметку все dto перенести в библиотеку классов
                var tickets = JsonSerializer.Deserialize<List<GetSupportAnswerDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                await App.Current.Dispatcher.BeginInvoke(() =>
                {
                    SupportAnswers.Clear();
                    
                    foreach (var ticket in tickets)
                    {
                        SupportAnswers.Add(new SupportAnswer
                        {
                            Id = ticket.Id,
                            AnsweredTicket = ticket.TicketName,
                            AnsweredTicketContent = ticket.TicketContent
                        });
                    }
                });
            }
            else
            {
                var errors = await response.Content.ReadFromJsonAsync<ErrorDto>();
                
                System.Diagnostics.Debug.WriteLine($"ошибка {errors}");
                Console.WriteLine(errors);
                System.Windows.MessageBox.Show($"Ошибка {errors}");
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка {ex}");
            throw;
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}