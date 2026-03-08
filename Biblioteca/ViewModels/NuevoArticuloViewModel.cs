using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Biblioteca.Models;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.Input;

namespace Biblioteca.ViewModels;

public partial class NuevoArticuloViewModel:ViewModelBase
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GuardarCommand))]
    private string titulo="";

    [ObservableProperty] 
    [NotifyCanExecuteChangedFor(nameof(GuardarCommand))]
    private int anio = DateTime.Now.Year;
    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GuardarCommand))]
    private string isbn="";

    [ObservableProperty] private bool esLibro = true;
    
    
    //Este es el comando que se enlaza al botón
    [RelayCommand(CanExecute = nameof(PuedeGuardar))]
    private void Guardar()
    {
        //No hace falta código aquí, el cierre de ventana lo hace la vista
    }
    private bool PuedeGuardar()
    {
        // 1. El título no puede estar vacío
        bool tituloOK = !string.IsNullOrWhiteSpace(Titulo);
    
        // 2. Usamos la función de validación que tienes en la clase Articulo
        // Esta es la que dice que debe ser >= 1500
        bool anioOK = Articulo.ValidarAnio(Anio);
    
        // 3. Si es libro, el ISBN debe ser válido (si es audiolibro, ignoramos el ISBN)
        bool isbnOK = EsLibro ? Libro.ValidarISBN(Isbn) : true;

        // Solo si todo es true, se podrá pulsar "Guardar"
        return tituloOK && anioOK && isbnOK;
    }
  
    
   
    
    public Articulo CrearArticulo()
    {
        if (EsLibro)
        {
            return new Libro
            {
                Titulo = Biblioteca.Services.BibliotecaUtils.FormatearTitulo(Titulo),
                Anio = Anio,
                ISBN = Isbn,
                FechaAdquisicion = DateTime.Now
            };
        }
        else
        {
            return new Audiolibro
            {
                Titulo = Biblioteca.Services.BibliotecaUtils.FormatearTitulo(Titulo),
                Anio = Anio,
                FechaAdquisicion = DateTime.Now,
                FechaInicioDisponibilidad = DateTime.Now,
                FechaFinDisponibilidad = DateTime.Now.AddMonths(1)
            };
        }
    }
}