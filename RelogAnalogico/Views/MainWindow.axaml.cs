using Avalonia.Controls;
using RelogAnalogico.ViewModels;

namespace RelogAnalogico.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}