using Biblioteca.ViewModels;

namespace Biblioteca.Views;
using Avalonia.Controls;
public partial class MainWindowView: Window
{
    public MainWindowView()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}