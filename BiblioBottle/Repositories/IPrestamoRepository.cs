using System;
using System.Collections.Generic;
using BiblioBottle.Models;

namespace BiblioBottle.Repositories;

public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo prestamo);
    bool Eliminar(long id);
    int ContarActivos();
    long RegistrarPrestamoConTransaccion(Prestamo prestamo);
    bool RegistrarDevolucionConTransaccion(long prestamoId, DateTime fechaDevolucion);
}