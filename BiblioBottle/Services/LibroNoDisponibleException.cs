using System;

namespace BiblioBottle.Services;

public class LibroNoDisponibleException : Exception
{
    public LibroNoDisponibleException(string mensaje) : base(mensaje)
    {
    }
}