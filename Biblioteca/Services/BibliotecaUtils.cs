namespace Biblioteca.Services;

public static class BibliotecaUtils
{
    public static string FormatearTitulo(string titulo)
    {
        titulo = titulo.Trim();

        if (string.IsNullOrWhiteSpace(titulo))
            return titulo;

        return char.ToUpper(titulo[0]) + titulo.Substring(1);
    }
}