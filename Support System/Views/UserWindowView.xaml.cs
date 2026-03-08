using System.Windows;
using Support_System.ViewModels;

namespace Support_System.Views;

public partial class UserWindowView : Window
{
    public UserWindowView()
    {
        InitializeComponent();
        DataContext = new UserViewModel();
    }
}