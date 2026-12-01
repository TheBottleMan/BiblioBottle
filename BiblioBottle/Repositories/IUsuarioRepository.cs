using System.Collections.Generic;
using BiblioBottle.Models;

namespace BiblioBottle.Repositories;

public interface IUsuarioRepository
{
    long Crear(Usuario usuario);
    IReadOnlyList<Usuario> ObtenerTodos();
    Usuario? ObtenerPorId(long id);
    bool Actualizar(Usuario usuario);
    bool Eliminar(long id);
    int ContarTotal();
    int ContarActivos();
}