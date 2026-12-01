using System;
using System.Collections.Generic;
using BiblioBottle.Data;
using BiblioBottle.Models;
using Microsoft.Data.Sqlite;

namespace BiblioBottle.Repositories;

public class LibroRepository : ILibroRepository
{
    private readonly Database _database;

    public LibroRepository(Database database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    public long Crear(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO libros (isbn, titulo, autor, anio, categoria, disponible)
            VALUES ($isbn, $titulo, $autor, $anio, $categoria, $disponible)
            RETURNING id;
        ";
        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.Anio);
        command.Parameters.AddWithValue("$categoria", libro.Categoria);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

        object? result = command.ExecuteScalar();
        long nuevoId = Convert.ToInt64(result);
        libro.Id = (int)nuevoId;
        return nuevoId;
    }

    public IReadOnlyList<Libro> ObtenerTodos()
    {
        var libros = new List<Libro>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, isbn, titulo, autor, anio, categoria, disponible
            FROM libros
            ORDER BY id ASC;
        ";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    public Libro? ObtenerPorId(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, isbn, titulo, autor, anio, categoria, disponible
            FROM libros
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearLibro(reader);
        }

        return null;
    }

    public bool Actualizar(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE libros
            SET isbn = $isbn,
                titulo = $titulo,
                autor = $autor,
                anio = $anio,
                categoria = $categoria,
                disponible = $disponible
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", libro.Id);
        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.Anio);
        command.Parameters.AddWithValue("$categoria", libro.Categoria);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            DELETE FROM libros
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int ContarTotal()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM libros;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public int ContarDisponibles()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM libros WHERE disponible = 1;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static Libro MapearLibro(SqliteDataReader reader)
    {
        int id = reader.GetInt32(reader.GetOrdinal("id"));
        string isbn = reader.GetString(reader.GetOrdinal("isbn"));
        string titulo = reader.GetString(reader.GetOrdinal("titulo"));
        string autor = reader.GetString(reader.GetOrdinal("autor"));
        int anio = reader.GetInt32(reader.GetOrdinal("anio"));
        string categoria = reader.GetString(reader.GetOrdinal("categoria"));
        bool disponible = reader.GetInt32(reader.GetOrdinal("disponible")) == 1;

        return new Libro(id, isbn, titulo, autor, anio, categoria, disponible);
    }
}