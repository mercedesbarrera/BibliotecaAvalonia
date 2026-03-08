using System;
using System.Collections.Generic;

namespace Biblioteca.Services;
using Microsoft.Data.Sqlite;
using Biblioteca.Models;
public class DatabaseService
{
    private string connectionString = "Data Source=biblioteca.db";


    public SqliteConnection CrearConexion()
    {
        return new SqliteConnection(connectionString);
    }

    public void InicializarBD()
    {
        using var con=CrearConexion();

        con.Open();

        var cmd = con.CreateCommand();

        cmd.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Articulos(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT,
                Anio INTEGER,
                FechaAdquisicion TEXT,
                Tipo TEXT,
                ISBN TEXT
             );";
        
        cmd.CommandText += @"
    CREATE TABLE IF NOT EXISTS Valoraciones(
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        ArticuloId INTEGER,
        Nota INTEGER,
        Comentario TEXT,
        FOREIGN KEY(ArticuloId) REFERENCES Articulos(Id)
    );";

        cmd.ExecuteNonQuery();
    }

    public void InsertarLibro(Libro libro)
    {
        using var con = CrearConexion();
        con.Open();
        var cmd = con.CreateCommand();
        
        //Usamos parámetros para evitar inyección SQL (importante en DAM)
        cmd.CommandText = @"
            INSERT INTO Articulos (Titulo, Anio, FechaAdquisicion, Tipo, ISBN)
            VALUES (@titulo,@anio,@fecha,'Libro',@isbn)";
        
        cmd.Parameters.AddWithValue("@titulo", libro.Titulo);
        cmd.Parameters.AddWithValue("@anio", libro.Anio);
        cmd.Parameters.AddWithValue("@fecha", libro.FechaAdquisicion.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@isbn", libro.ISBN);
        
        cmd.ExecuteNonQuery();
    }
    public void InsertarAudiolibro(Audiolibro audio)
    {
        using var con = CrearConexion();
        con.Open();
        var cmd = con.CreateCommand();
    
        // Insertamos en la tabla Articulos. 
        // Ponemos 'Audiolibro' en la columna Tipo y dejamos el ISBN como NULL.
        cmd.CommandText = @"
        INSERT INTO Articulos (Titulo, Anio, FechaAdquisicion, Tipo, ISBN)
        VALUES (@titulo, @anio, @fecha, 'Audiolibro', NULL)";
    
        cmd.Parameters.AddWithValue("@titulo", audio.Titulo);
        cmd.Parameters.AddWithValue("@anio", audio.Anio);
        cmd.Parameters.AddWithValue("@fecha", audio.FechaAdquisicion.ToString("yyyy-MM-dd"));
    
        cmd.ExecuteNonQuery();
    }
    public List<Articulo> ObtenerTodos()
    {
        var lista = new List<Articulo>();
        using var con = CrearConexion();
        con.Open();
        var cmd = con.CreateCommand();
    
        // 1. Pedimos también la columna TIPO para saber qué objeto crear
        cmd.CommandText = "SELECT Id, Titulo, Anio, ISBN, Tipo FROM Articulos";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string titulo = reader.IsDBNull(1) ? "" : reader.GetString(1);
            int anio = reader.GetInt32(2);
            string isbn = reader.IsDBNull(3) ? "" : reader.GetString(3);
            string tipo = reader.IsDBNull(4) ? "Libro" : reader.GetString(4);

            
            
            // 2. Dependiendo del tipo, creamos un objeto u otro
            if (tipo == "Audiolibro")
            {
                lista.Add(new Audiolibro {
                    Id = id,
                    Titulo = titulo,
                    Anio = anio,
                    FechaAdquisicion = DateTime.Now // O la fecha de la BD si la parseas
                });
            }
            else // Por defecto es Libro
            {
                lista.Add(new Libro {
                    Id = id,
                    Titulo = titulo,
                    Anio = anio,
                    ISBN = isbn
                });
            }
        }
        return lista;
    }
    public void ActualizarArticulo(Articulo articulo)
    {
        using var con = CrearConexion();
        con.Open();
        var cmd = con.CreateCommand();

        // Actualizamos los campos comunes (Titulo y Anio) 
        // y el ISBN solo si es un Libro.
        if (articulo is Libro libro)
        {
            cmd.CommandText = @"
            UPDATE Articulos 
            SET Titulo=@titulo, Anio=@anio, ISBN=@isbn
            WHERE Id=@id";
            cmd.Parameters.AddWithValue("@isbn", libro.ISBN);
        }
        else
        {
            // Si es Audiolibro, el ISBN no se toca (o se deja NULL)
            cmd.CommandText = @"
            UPDATE Articulos 
            SET Titulo=@titulo, Anio=@anio
            WHERE Id=@id";
        }
    
        cmd.Parameters.AddWithValue("@id", articulo.Id);
        cmd.Parameters.AddWithValue("@titulo", articulo.Titulo);
        cmd.Parameters.AddWithValue("@anio", articulo.Anio);

        cmd.ExecuteNonQuery();
    }
    public void EliminarArticulo(int id)
    {
        using var con = CrearConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Articulos WHERE Id=@id";

        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }

    public void InsertarValoracion(int articuloId, int nota, string comentario)
    {
        using var con = CrearConexion();
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Valoraciones (ArticuloId, Nota, Comentario) VALUES (@id, @n, @c)";
        cmd.Parameters.AddWithValue("@id", articuloId);
        cmd.Parameters.AddWithValue("@n", nota);
        cmd.Parameters.AddWithValue("@c", comentario ?? "");
        cmd.ExecuteNonQuery();
    }
}