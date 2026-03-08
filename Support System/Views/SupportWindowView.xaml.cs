using System.Windows;
using Support_System.ViewModels;

namespace Support_System.Views;

public partial class SupportWindowView : Window
{
    public SupportWindowView()
    {
        InitializeComponent();
        DataContext = new SupportViewModel();
    }
}