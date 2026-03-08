using System;
using System.Collections.Generic;
using System.Linq;

namespace Biblioteca.Models;

public abstract class Articulo
{
    public int Id { get; set; }

    public string Titulo { get; set; }

    public int Anio { get; set; }
    
    public DateTime FechaAdquisicion { get; set; }

    public List<Valoracion> Valoraciones { get; set; } = new();

    public string Tipo => GetType().Name;
    
    // Al usar '=>' (cuerpo de expresión), Avalonia lo detecta como una propiedad vinculable
    public double ValoracionMedia => Valoraciones.Any() ? Valoraciones.Average(v => v.Nota) : 0;
    
    public static bool ValidarAnio(int anio)
    {
        int actual = DateTime.Now.Year;
        return anio >= 1500 && anio <= actual;
    }

    
}