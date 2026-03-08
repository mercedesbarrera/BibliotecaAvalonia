using Biblioteca.Models;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Biblioteca.ViewModels;


public  partial class DetalleArticuloViewModel: ViewModelBase
{
    [ObservableProperty] private Articulo _articulo;
    [ObservableProperty] private int _nuevaNota = 5;
    [ObservableProperty] private string _nuevoComentario = "";

    public DetalleArticuloViewModel(Articulo art)
    {
        Articulo = art;
    }

    [RelayCommand]
    public void AgregarValoracion()
    {
        if (NuevaNota >= 0 && NuevaNota <= 10)
        {
            var db = new DatabaseService();
            db.InsertarValoracion(Articulo.Id, NuevaNota, NuevoComentario);
            
            // Actualizamos el objeto en memoria para que se vea el cambio
            Articulo.Valoraciones.Add(new Valoracion { Nota = NuevaNota, Comentario = NuevoComentario });
            
            NuevoComentario = ""; // Limpiamos el campo
        }
    } 
}