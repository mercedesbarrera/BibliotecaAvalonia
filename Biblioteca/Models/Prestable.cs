namespace Biblioteca.Models;

public abstract class Prestable: Articulo
{
    public static int DiasMaxPrestamo = 31;
    
    public bool Prestado { get; set; }
}