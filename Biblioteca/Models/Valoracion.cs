namespace Biblioteca.Models;

public class Valoracion
{
    public string UsuarioId { get; set; }
    public int Nota {get; set;}
    public string? Comentario { get; set; }
}