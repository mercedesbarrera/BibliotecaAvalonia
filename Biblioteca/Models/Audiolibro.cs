using System;

namespace Biblioteca.Models;

public class Audiolibro:Valorable
{
    public DateTime FechaInicioDisponibilidad { get; set; }
    public DateTime FechaFinDisponibilidad { get; set; }
}