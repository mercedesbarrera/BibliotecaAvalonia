using System;
using Biblioteca.ViewModels;


namespace Biblioteca.Models;

public abstract class Valorable: Articulo
{
    public void AnadirValoracion(int puntuacion, string usuarioId, string? comentario = null)
    {
        if (puntuacion < 0 || puntuacion > 10)
            throw new Exception("La nota debe estar entre 0 y 10");

        Valoracion v = new Valoracion
        {
            Nota = puntuacion,
            UsuarioId = usuarioId,
            Comentario = comentario
        };

        Valoraciones.Add(v);
    }

}