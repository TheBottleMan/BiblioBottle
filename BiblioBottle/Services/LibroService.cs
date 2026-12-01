using System;
using System.Collections.Generic;
using System.Linq;
using BiblioBottle.Models;
using BiblioBottle.Repositories;

namespace BiblioBottle.Services;

public class LibroService
{
    private readonly ILibroRepository _repositorio;

    public LibroService(ILibroRepository repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
    }

    public long AgregarLibro(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);
        if (string.IsNullOrWhiteSpace(libro.Titulo))
            throw new ArgumentException("El título del libro es obligatorio.", nameof(libro));
        if (string.IsNullOrWhiteSpace(libro.Autor))
            throw new ArgumentException("El autor del libro es obligatorio.", nameof(libro));
        if (string.IsNullOrWhiteSpace(libro.Isbn))
            throw new ArgumentException("El ISBN del libro es obligatorio.", nameof(libro));
        if (libro.Anio <= 0)
            throw new ArgumentOutOfRangeException(nameof(libro.Anio), "El año debe ser mayor que cero.");

        return _repositorio.Crear(libro);
    }

    public bool ActualizarLibro(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);
        return _repositorio.Actualizar(libro);
    }

    public bool EliminarLibro(long id)
    {
        Libro? libro = _repositorio.ObtenerPorId(id);
        if (libro == null) return false;

        if (!libro.Disponible)
        {
            Console.WriteLine("Validación: No se puede eliminar el libro porque actualmente está prestado.");
            return false;
        }

        return _repositorio.Eliminar(id);
    }

    public List<Libro> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos().ToList();
    }

    public Libro? ObtenerPorId(long id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public List<Libro> BuscarPorIsbn(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return new List<Libro>();
        string filtro = isbn.Trim();
        return _repositorio.ObtenerTodos()
            .Where(l => l.Isbn.Contains(filtro, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Libro> BuscarPorTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo)) return new List<Libro>();
        string filtro = titulo.Trim();
        return _repositorio.ObtenerTodos()
            .Where(l => l.Titulo.Contains(filtro, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Libro> BuscarPorAutor(string autor)
    {
        if (string.IsNullOrWhiteSpace(autor)) return new List<Libro>();
        string filtro = autor.Trim();
        return _repositorio.ObtenerTodos()
            .Where(l => l.Autor.Contains(filtro, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Libro> OrdenarPorTitulo()
    {
        return _repositorio.ObtenerTodos()
            .OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public List<Libro> OrdenarPorAnio()
    {
        return _repositorio.ObtenerTodos()
            .OrderBy(l => l.Anio)
            .ThenBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public int ObtenerTotalLibros()
    {
        return _repositorio.ContarTotal();
    }

    public int ObtenerLibrosDisponibles()
    {
        return _repositorio.ContarDisponibles();
    }

    public int ObtenerLibrosPrestados()
    {
        int total = _repositorio.ContarTotal();
        int disponibles = _repositorio.ContarDisponibles();
        return Math.Max(0, total - disponibles);
    }
}