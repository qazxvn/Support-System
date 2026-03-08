using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using ClassLibrary1.Other;
using CommunityToolkit.Mvvm.Input;
using Support_System.Models;
using Support_System.Services;

namespace Support_System.ViewModels;

public class ModeratorViewModel : INotifyPropertyChanged
{
    private readonly HttpClientService _httpClientService;
    private readonly SignalRService _service;

    public ObservableCollection<Support> Supports { get; } = new();

    private Support _support;

    public Support SelectedSupport
    {
        get => _support;
        set
        {
            _support = value;
            OnPropertyChanged(nameof(SelectedSupport));
        }
    }
    
    public AsyncRelayCommand<Support> DeleteSupportCommand { get; }
    
    public ModeratorViewModel()
    {
        _httpClientService = HttpClientService.Service;
        _service = SignalRService.Instance;

        _service.OnNewSupportReceived += AddNewSupport;

        DeleteSupportCommand = new AsyncRelayCommand<Support>(DeleteSupport);

        Task.Run(async () => await GetSupports());
    }

    private async Task DeleteSupport(Support support)
    {
        try
        {
            var sup = new DeleteSupportDto(support.Id, support.SupportName);

            var response = await _httpClientService.Client.PostAsJsonAsync("api/moderator/DeleteSupport", sup);

            if (response.IsSuccessStatusCode)
            {
                Supports.Remove(support);
            }
            else
            {
                System.Windows.MessageBox.Show("Ошибка ");
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка {ex}");
            throw;
        }
    }

    private void AddNewSupport(string supportName, string id)
    {
        App.Current.Dispatcher.BeginInvoke(() =>
        {
            Supports.Add(new Support
            {
                Id = id,
                SupportName = supportName
            });
        });
    }
    
    private async Task GetSupports()
    {
        try
        {
            var response = await _httpClientService.Client.GetFromJsonAsync<List<Support>>("api/moderator/getSupports");

            if (response is null) System.Windows.MessageBox.Show("Ошибка запроса");

            await App.Current.Dispatcher.BeginInvoke(() =>
            {
                Supports.Clear();
                
                foreach (var support in response)
                {
                    Supports.Add(new Support
                    {
                        Id = support.Id,
                        SupportName = support.SupportName
                    });
                }
            });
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