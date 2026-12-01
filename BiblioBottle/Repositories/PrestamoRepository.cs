using System;
using System.Collections.Generic;
using System.Globalization;
using BiblioBottle.Data;
using BiblioBottle.Models;
using Microsoft.Data.Sqlite;

namespace BiblioBottle.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;

    public PrestamoRepository(Database database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    public long Crear(Prestamo prestamo)
    {
        ArgumentNullException.ThrowIfNull(prestamo);

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
            VALUES ($libro_id, $usuario_id, $fecha_prestamo, $fecha_limite, $fecha_devolucion, $estado)
            RETURNING id;
        ";
        command.Parameters.AddWithValue("$libro_id", prestamo.LibroId);
        command.Parameters.AddWithValue("$usuario_id", prestamo.UsuarioId);
        command.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("o", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$fecha_devolucion",
            prestamo.FechaDevolucion.HasValue
                ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture)
                : DBNull.Value);
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

        object? result = command.ExecuteScalar();
        long nuevoId = Convert.ToInt64(result);
        prestamo.Id = (int)nuevoId;
        return nuevoId;
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        var prestamos = new List<Prestamo>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado
            FROM prestamos
            ORDER BY id ASC;
        ";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            prestamos.Add(MapearPrestamo(reader));
        }

        return prestamos;
    }

    public Prestamo? ObtenerPorId(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado
            FROM prestamos
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearPrestamo(reader);
        }

        return null;
    }

    public bool Actualizar(Prestamo prestamo)
    {
        ArgumentNullException.ThrowIfNull(prestamo);

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE prestamos
            SET libro_id = $libro_id,
                usuario_id = $usuario_id,
                fecha_prestamo = $fecha_prestamo,
                fecha_limite = $fecha_limite,
                fecha_devolucion = $fecha_devolucion,
                estado = $estado
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", prestamo.Id);
        command.Parameters.AddWithValue("$libro_id", prestamo.LibroId);
        command.Parameters.AddWithValue("$usuario_id", prestamo.UsuarioId);
        command.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("o", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$fecha_devolucion",
            prestamo.FechaDevolucion.HasValue
                ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture)
                : DBNull.Value);
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            DELETE FROM prestamos
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int ContarActivos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo';";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public long RegistrarPrestamoConTransaccion(Prestamo prestamo)
    {
        ArgumentNullException.ThrowIfNull(prestamo);

        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var insertCmd = connection.CreateCommand();
            insertCmd.Transaction = transaction;
            insertCmd.CommandText = @"
                INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES ($libro_id, $usuario_id, $fecha_prestamo, $fecha_limite, $fecha_devolucion, $estado)
                RETURNING id;
            ";
            insertCmd.Parameters.AddWithValue("$libro_id", prestamo.LibroId);
            insertCmd.Parameters.AddWithValue("$usuario_id", prestamo.UsuarioId);
            insertCmd.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("o", CultureInfo.InvariantCulture));
            insertCmd.Parameters.AddWithValue("$fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
            insertCmd.Parameters.AddWithValue("$fecha_devolucion",
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture)
                    : DBNull.Value);
            insertCmd.Parameters.AddWithValue("$estado", EstadoPrestamo.Activo.ToString());

            long nuevoId = Convert.ToInt64(insertCmd.ExecuteScalar());
            prestamo.Id = (int)nuevoId;
            prestamo.Estado = EstadoPrestamo.Activo;

            using var updateLibroCmd = connection.CreateCommand();
            updateLibroCmd.Transaction = transaction;
            updateLibroCmd.CommandText = @"
                UPDATE libros
                SET disponible = 0
                WHERE id = $libro_id AND disponible = 1;
            ";
            updateLibroCmd.Parameters.AddWithValue("$libro_id", prestamo.LibroId);

            int filasActualizadas = updateLibroCmd.ExecuteNonQuery();
            if (filasActualizadas == 0)
            {
                throw new InvalidOperationException("El libro no está disponible o no existe en la base de datos.");
            }

            transaction.Commit();
            return nuevoId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool RegistrarDevolucionConTransaccion(long prestamoId, DateTime fechaDevolucion)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            int libroId;
            using (var selectCmd = connection.CreateCommand())
            {
                selectCmd.Transaction = transaction;
                selectCmd.CommandText = @"
                    SELECT libro_id
                    FROM prestamos
                    WHERE id = $id AND estado != 'Devuelto';
                ";
                selectCmd.Parameters.AddWithValue("$id", prestamoId);

                object? libroObj = selectCmd.ExecuteScalar();
                if (libroObj == null || libroObj == DBNull.Value)
                {
                    transaction.Rollback();
                    return false;
                }

                libroId = Convert.ToInt32(libroObj);
            }

            using (var updatePrestamoCmd = connection.CreateCommand())
            {
                updatePrestamoCmd.Transaction = transaction;
                updatePrestamoCmd.CommandText = @"
                    UPDATE prestamos
                    SET estado = 'Devuelto',
                        fecha_devolucion = $fecha_devolucion
                    WHERE id = $id;
                ";
                updatePrestamoCmd.Parameters.AddWithValue("$id", prestamoId);
                updatePrestamoCmd.Parameters.AddWithValue("$fecha_devolucion", fechaDevolucion.ToString("o", CultureInfo.InvariantCulture));
                updatePrestamoCmd.ExecuteNonQuery();
            }

            using (var updateLibroCmd = connection.CreateCommand())
            {
                updateLibroCmd.Transaction = transaction;
                updateLibroCmd.CommandText = @"
                    UPDATE libros
                    SET disponible = 1
                    WHERE id = $libro_id;
                ";
                updateLibroCmd.Parameters.AddWithValue("$libro_id", libroId);
                updateLibroCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static Prestamo MapearPrestamo(SqliteDataReader reader)
    {
        int id = reader.GetInt32(reader.GetOrdinal("id"));
        int libroId = reader.GetInt32(reader.GetOrdinal("libro_id"));
        int usuarioId = reader.GetInt32(reader.GetOrdinal("usuario_id"));

        string fechaPrestamoStr = reader.GetString(reader.GetOrdinal("fecha_prestamo"));
        string fechaLimiteStr = reader.GetString(reader.GetOrdinal("fecha_limite"));

        DateTime fechaPrestamo = DateTime.Parse(fechaPrestamoStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        DateTime fechaLimite = DateTime.Parse(fechaLimiteStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

        DateTime? fechaDevolucion = null;
        int ordDevolucion = reader.GetOrdinal("fecha_devolucion");
        if (!reader.IsDBNull(ordDevolucion))
        {
            string fechaDevStr = reader.GetString(ordDevolucion);
            fechaDevolucion = DateTime.Parse(fechaDevStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }

        string estadoStr = reader.GetString(reader.GetOrdinal("estado"));
        EstadoPrestamo estado = Enum.Parse<EstadoPrestamo>(estadoStr, ignoreCase: true);

        return new Prestamo(id, libroId, usuarioId, fechaPrestamo, fechaLimite, fechaDevolucion, estado);
    }
}