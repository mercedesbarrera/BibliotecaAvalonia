using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Biblioteca.Views;

namespace Biblioteca.ViewModels;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Biblioteca.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using Biblioteca.Services;

public partial class MainWindowViewModel:ViewModelBase
{
    [ObservableProperty] private ObservableCollection<Articulo> articulos;
    
    // 1. Añadimos esta línea para que el filtro tenga de donde sacar los datos originales
    private List<Articulo> _listaCompleta = new();

    [ObservableProperty] private string buscador = "";

    public MainWindowViewModel()
    {
        DatabaseService db = new DatabaseService();
        db.InicializarBD();
        
        var listaBD = db.ObtenerTodos();
        
        // 2. Guardamos una copia en la lista privada y en la observable
        _listaCompleta = listaBD.Cast<Articulo>().ToList();
        Articulos = new ObservableCollection<Articulo>(_listaCompleta);
    }

    // 3. Esta función se ejecuta sola cuando escribes en el cuadro de texto
    partial void OnBuscadorChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            // Si el buscador está vacío, mostramos todo
            Articulos = new ObservableCollection<Articulo>(_listaCompleta);
        }
        else
        {
            // Si hay texto, filtramos la lista completa
            var filtrados = _listaCompleta
                .Where(a => a.Titulo.ToLower().Contains(value.ToLower()))
                .ToList();
            Articulos = new ObservableCollection<Articulo>(filtrados);
        }
    }


    [RelayCommand]
    private async Task NuevoArticulo()
    {
        // 1. Creamos la ventana
        var ventana = new NuevoArticuloView();
    
        // 2. Creamos el ViewModel nosotros mismos para tener el control
        var vmNuevo = new NuevoArticuloViewModel();
    
        // 3. Se lo asignamos a la ventana ANTES de abrirla
        ventana.DataContext = vmNuevo;

        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            // 4. Esperamos a que el usuario cierre la ventana
            var resultado = await ventana.ShowDialog<bool>(desktop.MainWindow);

            // 5. Si el resultado es true, usamos NUESTRO vmNuevo que creamos en el paso 2
            if (resultado)
            {
                //1. Lo añadimos a la lista visual 
                var nuevo = vmNuevo.CrearArticulo();
                Articulos.Add(nuevo);
                _listaCompleta.Add(nuevo);
                //2. Lo guardamos en la base de datos (Persistencia)
                DatabaseService db = new DatabaseService();
                if (nuevo is Libro libro)
                {
                    db.InsertarLibro(libro);
                }
                else if (nuevo is Audiolibro audio)
                {
                    db.InsertarAudiolibro(audio);  
                }
                
                   
                
            }
        }
    }


    [RelayCommand]
    private void EliminarArticulo(Articulo articulo)
    {
        if (articulo!=null)
        {
            // 1. Lo quitamos de la lista que ves en pantalla
            Articulos.Remove(articulo);
            _listaCompleta.Remove(articulo);
            // 2. Lo borramos de la base de datos para que no vuelva a salir
            DatabaseService db = new DatabaseService();
            // Eliminar artículo por id
            db.EliminarArticulo(articulo.Id);
            
            
        }
    }
    [RelayCommand]
    private async Task EditarArticulo(Articulo articulo)
    {
        if (articulo == null) return;

        // 1. Creamos la ventana de edición (reutilizamos la de NuevoArticulo)
        var ventana = new NuevoArticuloView();
    
        // 2. Creamos el ViewModel y lo rellenamos con los datos actuales del artículo
        var vmEditar = new NuevoArticuloViewModel();
        vmEditar.Titulo = articulo.Titulo;
        vmEditar.Anio = articulo.Anio;
    
        // Si es un libro, también pasamos el ISBN
        if (articulo is Libro libro)
        {
            vmEditar.Isbn = libro.ISBN;
        }

        // 3. Asignamos el ViewModel a la ventana
        ventana.DataContext = vmEditar;

        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            // 4. Abrimos la ventana y esperamos el resultado
            var resultado = await ventana.ShowDialog<bool>(desktop.MainWindow);

            // 5. Si el usuario pulsó "Guardar"
            if (resultado)
            {
                // Actualizamos los datos del objeto que ya tenemos en la lista
                articulo.Titulo = Biblioteca.Services.BibliotecaUtils.FormatearTitulo(vmEditar.Titulo);
                articulo.Anio = vmEditar.Anio;
                
                // Añade esto para actualizar la lista del filtro también:
                var itemOriginal = _listaCompleta.FirstOrDefault(a => a.Id == articulo.Id);
                if (itemOriginal != null)
                {
                    int idx = _listaCompleta.IndexOf(itemOriginal);
                    _listaCompleta[idx] = articulo;
                }
                
                if (articulo is Libro l)
                {
                    l.ISBN = vmEditar.Isbn;
                
                    // Guardamos los cambios en la Base de Datos
                    DatabaseService db = new DatabaseService();
                    db.ActualizarArticulo(articulo);
                }
            
                // Truco para que la tabla se entere de que el texto ha cambiado
                // Al ser una ObservableCollection, si reemplazamos el objeto se refresca la fila
                int indice = Articulos.IndexOf(articulo);
                Articulos[indice] = null; // Forzamos refresco
                Articulos[indice] = articulo;
            }
        }
    }

    
    [RelayCommand]
    private void ExportarCsv()
    {
        CsvService csv = new();
        // Usamos Path.GetFullPath para asegurar que sabemos dónde cae
        string nombreArchivo = "catalogo_biblioteca.csv";
        csv.Exportar(Articulos.ToList(), nombreArchivo);
    
        // Esto imprimirá en la consola de Visual Studio dónde se ha guardado exactamente
        Console.WriteLine("Archivo guardado en: " + Path.GetFullPath(nombreArchivo));
    }

    public IEnumerable<Articulo> BuscarItems(
        List<string>? titulos = null,
        int? anio = null,
        string? tipo = null)
    {
        return Articulos.Where(a =>
            (titulos == null || titulos.Contains(a.Titulo)) &&
            (anio == null || a.Anio == anio) &&
            (tipo == null || a.Tipo == tipo));
    }

    [RelayCommand]
    private void Salir()
    {
        // Esta es la forma estándar de cerrar una app en Avalonia
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
/// Dentro de MainWindowViewModel.cs

[ObservableProperty] private int _nuevaNota = 5;
[ObservableProperty] private string _nuevoComentario = "";

[RelayCommand]
private void AgregarValoracion(object? parametro)
{
    // Usamos el parámetro que viene del CommandParameter del XAML
    if (parametro is Articulo articuloSeleccionado)
    {
        var db = new DatabaseService();
        db.InsertarValoracion(articuloSeleccionado.Id, NuevaNota, NuevoComentario);
        
        // Añadimos a la lista para actualizar la UI
        articuloSeleccionado.Valoraciones.Add(new Valoracion { 
            Nota = NuevaNota, 
            Comentario = NuevoComentario 
        });

        // Limpiar
        NuevoComentario = "";
        NuevaNota = 5;

        // Esto fuerza al DataGrid a refrescar la columna "Media"
        OnPropertyChanged(nameof(Articulos));
    }
}
}