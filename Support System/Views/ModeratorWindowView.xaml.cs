using System.Windows;
using Support_System.ViewModels;

namespace Support_System.Views;

public partial class ModeratorWindowView : Window
{
    public ModeratorWindowView()
    {
        InitializeComponent();
        DataContext = new ModeratorViewModel();
    }
}