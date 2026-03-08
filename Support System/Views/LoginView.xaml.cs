using System.Windows;
using Support_System.ViewModels;

namespace Support_System.Views;

public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = new LoginViewModel();
    }
}