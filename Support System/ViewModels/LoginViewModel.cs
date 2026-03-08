using System.ComponentModel;
using System.Net.Http.Json;
using System.Windows;
using ClassLibrary1.Auth;
using ClassLibrary1.ResponsesDto;
using CommunityToolkit.Mvvm.Input;
using Support_System.Models;
using Support_System.Services;
using Support_System.Views;

namespace Support_System.ViewModels;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly HttpClientService _httpClientService;
    private readonly SignalRService _service;
    
    private string _email;
    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(nameof(Email));
        }
    }

    private string _password;
    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged(nameof(Password));
        }
    }

    public LoginViewModel()
    {
        _httpClientService = HttpClientService.Service;
        _service = SignalRService.Instance;

        LoginCommand = new AsyncRelayCommand(Login, CanLogin);
        MovingToRegisterCommand = new RelayCommand<Window>(RegisterMoving);
    }
    
    public RelayCommand<Window> MovingToRegisterCommand { get; }
    public AsyncRelayCommand LoginCommand { get; }

    private void RegisterMoving(Window currentWindow)
    {
        var window = new RegisterView();
        window.Show();
        
        currentWindow?.Close();
    }
    
    private bool CanLogin() => true;
    
    private async Task Login()
    {
        var model = new LoginDto
        {
            Email = Email,
            Password = Password
        };

        var response = await _httpClientService.Client.PostAsJsonAsync("api/user/login", model);

        if (response.IsSuccessStatusCode)
        {
            var loginResponseDto = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            await _service.StartConnection();
            await _service.SendRoleAsync(loginResponseDto.Role, Email);

            Current.Email = Email;

            if (loginResponseDto.Role == "Пользователь")
            {
                var view = new UserWindowView();
                view.Show();
            }
            else if (loginResponseDto.Role == "Сотрудник поддержки")
            {
                var view = new SupportWindowView();
                view.Show();
            }
            else if (loginResponseDto.Role == "Модератор")
            {
                var view = new ModeratorWindowView();
                view.Show();
            }
            System.Windows.MessageBox.Show("Вы вошли в аккаунт!");
        }
        else
        {
            System.Windows.MessageBox.Show("Ошибка входа.");
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}