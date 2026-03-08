using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using ClassLibrary1.Auth;
using ClassLibrary1.ResponsesDto;
using CommunityToolkit.Mvvm.Input;
using Support_System.Models;
using Support_System.Services;
using Support_System.Views;


namespace Support_System.ViewModels;

public class RegisterViewModel : INotifyPropertyChanged
{
    private readonly HttpClientService _httpClientService;
    private readonly SignalRService _service;
    
    public ObservableCollection<string> Roles { get; }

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

    private string _userName;
    public string UserName
    {
        get => _userName;
        set
        {
            _userName = value;
            OnPropertyChanged(nameof(UserName));
        }
    }
    
    private string _selectedRole;
    public string SelectedRole
    {
        get => _selectedRole;
        set
        {
            _selectedRole = value;
            OnPropertyChanged(nameof(SelectedRole));
        }
    }
    
    public RegisterViewModel()
    {
        Roles = new ObservableCollection<string>
        {
            "Пользователь",
            "Сотрудник поддержки",
            "Модератор"
        };

        _service = SignalRService.Instance;

        _httpClientService = HttpClientService.Service;
        
        RegisterCommand = new AsyncRelayCommand(Register, CanRegister);
        MovingToLoginWindow = new RelayCommand<Window>(LoginWindow);
    }
    
    public RelayCommand<Window> MovingToLoginWindow { get; }
    public AsyncRelayCommand RegisterCommand { get; }

    //Добавить проверку потом
    private bool CanRegister() => true;

    private void LoginWindow(Window currentWindow)
    {
        var window = new LoginView();
        window.Show();
        
        currentWindow?.Close();
    }
    
    private async Task Register()
    {
        var model = new RegisterDto
        {
            Email = Email,
            Password = Password,
            UserName = UserName,
            Role = SelectedRole
        };

        var response = await _httpClientService.Client.PostAsJsonAsync("api/user/register", model);

        if (response.IsSuccessStatusCode)
        {
            var registerResponseDto = await response.Content.ReadFromJsonAsync<RegisterResponseDto>();
            
            await _service.StartConnection();
            await _service.SendRoleAsync(registerResponseDto.Role, Email);

            Current.Email = Email;
            
            if (registerResponseDto.Role == "Пользователь")
            {
                var view = new UserWindowView();
                view.Show();
            }
            else if (registerResponseDto.Role == "Сотрудник поддержки")
            {
                var view = new SupportWindowView();
                view.Show();
            }
            else if(registerResponseDto.Role == "Модератор")
            {
                var view = new ModeratorWindowView();
                view.Show();
            }
            System.Windows.MessageBox.Show("Регистрация прошла успешно!");
        }
        else
        {
            System.Windows.MessageBox.Show("Ошибка регистрации");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}