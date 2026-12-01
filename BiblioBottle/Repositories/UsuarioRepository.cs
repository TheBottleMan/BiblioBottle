using System;
using System.Collections.Generic;
using BiblioBottle.Data;
using BiblioBottle.Models;
using Microsoft.Data.Sqlite;

namespace BiblioBottle.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;

    public UsuarioRepository(Database database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    public long Crear(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO usuarios (documento, nombre, contacto, activo)
            VALUES ($documento, $nombre, $contacto, $activo)
            RETURNING id;
        ";
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$contacto", usuario.Contacto);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        object? result = command.ExecuteScalar();
        long nuevoId = Convert.ToInt64(result);
        usuario.Id = (int)nuevoId;
        return nuevoId;
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        var usuarios = new List<Usuario>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, documento, nombre, contacto, activo
            FROM usuarios
            ORDER BY id ASC;
        ";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            usuarios.Add(MapearUsuario(reader));
        }

        return usuarios;
    }

    public Usuario? ObtenerPorId(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, documento, nombre, contacto, activo
            FROM usuarios
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearUsuario(reader);
        }

        return null;
    }

    public bool Actualizar(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE usuarios
            SET documento = $documento,
                nombre = $nombre,
                contacto = $contacto,
                activo = $activo
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", usuario.Id);
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$contacto", usuario.Contacto);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            DELETE FROM usuarios
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int ContarTotal()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM usuarios;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public int ContarActivos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE activo = 1;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static Usuario MapearUsuario(SqliteDataReader reader)
    {
        int id = reader.GetInt32(reader.GetOrdinal("id"));
        string documento = reader.GetString(reader.GetOrdinal("documento"));
        string nombre = reader.GetString(reader.GetOrdinal("nombre"));
        string contacto = reader.GetString(reader.GetOrdinal("contacto"));
        bool activo = reader.GetInt32(reader.GetOrdinal("activo")) == 1;

        return new Usuario(id, documento, nombre, contacto, activo);
    }
}