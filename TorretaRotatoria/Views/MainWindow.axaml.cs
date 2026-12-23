using Avalonia.Controls;
using TorretaRotatoria.ViewModels;

namespace TorretaRotatoria.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}