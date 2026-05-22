using System.Windows;
using TodoDesktop.Services;
using TodoDesktop.ViewModels;

namespace TodoDesktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new TodoStorageService());
    }
}
