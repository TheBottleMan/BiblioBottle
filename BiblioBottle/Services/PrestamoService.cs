using System;
using System.Collections.Generic;
using System.Linq;
using BiblioBottle.Models;
using BiblioBottle.Repositories;

namespace BiblioBottle.Services;

public class PrestamoService
{
    private readonly IPrestamoRepository _prestamoRepo;
    private readonly ILibroRepository _libroRepo;
    private readonly IUsuarioRepository _usuarioRepo;

    public PrestamoService(
        IPrestamoRepository prestamoRepo,
        ILibroRepository libroRepo,
        IUsuarioRepository usuarioRepo)
    {
        _prestamoRepo = prestamoRepo ?? throw new ArgumentNullException(nameof(prestamoRepo));
        _libroRepo = libroRepo ?? throw new ArgumentNullException(nameof(libroRepo));
        _usuarioRepo = usuarioRepo ?? throw new ArgumentNullException(nameof(usuarioRepo));
    }

    public long RegistrarPrestamo(int libroId, int usuarioId, int diasPrestamo = 7)
    {
        if (diasPrestamo <= 0)
            throw new ArgumentOutOfRangeException(nameof(diasPrestamo), "Los días de préstamo deben ser mayores a cero.");

        Libro? libro = _libroRepo.ObtenerPorId(libroId);
        if (libro == null)
            throw new InvalidOperationException($"No existe un libro con ID {libroId}.");

        if (!libro.Disponible)
            throw new LibroNoDisponibleException($"El libro \"{libro.Titulo}\" no está disponible para préstamo.");

        Usuario? usuario = _usuarioRepo.ObtenerPorId(usuarioId);
        if (usuario == null)
            throw new InvalidOperationException($"No existe un usuario con ID {usuarioId}.");

        if (!usuario.Activo)
            throw new InvalidOperationException($"El usuario \"{usuario.Nombre}\" se encuentra inactivo.");

        DateTime ahora = DateTime.Now;
        var prestamo = new Prestamo(
            0,
            libroId,
            usuarioId,
            ahora,
            ahora.AddDays(diasPrestamo),
            null,
            EstadoPrestamo.Activo);

        return _prestamoRepo.RegistrarPrestamoConTransaccion(prestamo);
    }

    public bool RegistrarDevolucion(long prestamoId)
    {
        return _prestamoRepo.RegistrarDevolucionConTransaccion(prestamoId, DateTime.Now);
    }

    public bool EliminarPrestamo(long id)
    {
        Prestamo? prestamo = _prestamoRepo.ObtenerPorId(id);
        if (prestamo == null) return false;

        if (prestamo.Estado == EstadoPrestamo.Activo)
        {
            Console.WriteLine("Regla: El préstamo estaba activo; se registra devolución antes de eliminar.");
            _prestamoRepo.RegistrarDevolucionConTransaccion(id, DateTime.Now);
        }

        return _prestamoRepo.Eliminar(id);
    }

    public List<Prestamo> ObtenerTodos()
    {
        return _prestamoRepo.ObtenerTodos().ToList();
    }

    public Prestamo? BuscarPorId(long id)
    {
        return _prestamoRepo.ObtenerPorId(id);
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        return _prestamoRepo.ObtenerTodos()
            .Where(p => p.Estado == estado)
            .ToList();
    }

    public List<Prestamo> OrdenarPorFechaLimite()
    {
        return _prestamoRepo.ObtenerTodos()
            .OrderBy(p => p.FechaLimite)
            .ToList();
    }

    public int ObtenerTotalPrestamos()
    {
        return _prestamoRepo.ObtenerTodos().Count;
    }

    public int ObtenerPrestamosActivos()
    {
        return _prestamoRepo.ContarActivos();
    }

    public int ObtenerPrestamosVencidos()
    {
        return _prestamoRepo.ObtenerTodos()
            .Count(p => p.Estado == EstadoPrestamo.Vencido || (p.Estado == EstadoPrestamo.Activo && p.EstaVencido()));
    }

    public int ObtenerPrestamosDevueltos()
    {
        return _prestamoRepo.ObtenerTodos()
            .Count(p => p.Estado == EstadoPrestamo.Devuelto);
    }

    public double ObtenerPromedioDiasPrestamo()
    {
        var todos = _prestamoRepo.ObtenerTodos();
        if (todos.Count == 0) return 0.0;
        return todos.Average(p => p.DiasTranscurridos());
    }
}