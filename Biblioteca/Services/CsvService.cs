using System.Collections.Generic;
using Biblioteca.Models;

namespace Biblioteca.Services;
using System.Text;
using System.IO;

public class CsvService
{
    public void Exportar(List<Articulo> articulos, string ruta)
    {
        var sb = new StringBuilder();
        sb.AppendLine(("Titulo,Anio,Tipo"));
        foreach (var a in  articulos )
        {
            sb.AppendLine($"{a.Titulo},{a.Anio},{a.GetType().Name}");
        }
        
        File.WriteAllText(ruta, sb.ToString());
    }
}