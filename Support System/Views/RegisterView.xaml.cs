using System.Windows;
using Support_System.ViewModels;

namespace Support_System.Views;

public partial class RegisterView : Window
{
    public RegisterView()
    {
        InitializeComponent();
        DataContext = new RegisterViewModel();
    }
}