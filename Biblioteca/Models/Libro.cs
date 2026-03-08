namespace Biblioteca.Models;

public class Libro : Prestable
{
    // Constructor vacío necesario para que la BD pueda instanciarlo
    public Libro() : base() { }

    public Libro(string titulo, int anio, string isbn) : base()
    {
        Titulo = titulo;
        Anio = anio;
        ISBN = isbn;
    }

    public string ISBN { get; set; }

    public static bool ValidarISBN(string isbn)
    {
        if (isbn.Length != 10)
        {
            return false;
        }

        int suma = 0;

        for (int i = 0; i < 10; i++)
        {
            suma += (isbn[i] - '0') * (10 - i);
        }
        return suma % 11 == 0;
    }
}