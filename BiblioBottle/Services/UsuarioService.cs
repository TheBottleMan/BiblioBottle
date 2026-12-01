using System;
using System.Collections.Generic;
using System.Linq;
using BiblioBottle.Models;
using BiblioBottle.Repositories;

namespace BiblioBottle.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
    }

    public long AgregarUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        if (string.IsNullOrWhiteSpace(usuario.Documento))
            throw new ArgumentException("El documento del usuario es obligatorio.", nameof(usuario));
        if (string.IsNullOrWhiteSpace(usuario.Nombre))
            throw new ArgumentException("El nombre del usuario es obligatorio.", nameof(usuario));

        return _repositorio.Crear(usuario);
    }

    public bool ActualizarUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        return _repositorio.Actualizar(usuario);
    }

    public bool EliminarUsuario(long id, bool tienePrestamosActivos = false)
    {
        Usuario? usuario = _repositorio.ObtenerPorId(id);
        if (usuario == null) return false;

        if (tienePrestamosActivos)
        {
            Console.WriteLine("Validación: No se puede eliminar el usuario porque tiene préstamos activos.");
            return false;
        }

        return _repositorio.Eliminar(id);
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos().ToList();
    }

    public Usuario? ObtenerPorId(long id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public List<Usuario> BuscarPorDocumento(string documento)
    {
        if (string.IsNullOrWhiteSpace(documento)) return new List<Usuario>();
        string filtro = documento.Trim();
        return _repositorio.ObtenerTodos()
            .Where(u => u.Documento.Contains(filtro, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return new List<Usuario>();
        string filtro = nombre.Trim();
        return _repositorio.ObtenerTodos()
            .Where(u => u.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Usuario> OrdenarPorNombre()
    {
        return _repositorio.ObtenerTodos()
            .OrderBy(u => u.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public int ObtenerTotalUsuarios()
    {
        return _repositorio.ContarTotal();
    }

    public int ObtenerUsuariosActivos()
    {
        return _repositorio.ContarActivos();
    }

    public int ObtenerUsuariosInactivos()
    {
        int total = _repositorio.ContarTotal();
        int activos = _repositorio.ContarActivos();
        return Math.Max(0, total - activos);
    }
}