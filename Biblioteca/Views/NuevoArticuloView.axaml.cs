using Avalonia.Interactivity;
using Avalonia.Controls;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;


public partial class NuevoArticuloView: Window
{
    public NuevoArticuloView()
    {
        InitializeComponent();
    }

    private void Guardar_Click(object? sender, RoutedEventArgs e)
    {
        // Solo cerramos si el ViewModel dice que los datos son válidos
        var vm = (NuevoArticuloViewModel)this.DataContext;
        if (vm.GuardarCommand.CanExecute(null)) 
        {
            Close(true);
        }
    }
}