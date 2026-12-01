using System;
using System.Collections.Generic;
using BiblioBottle.Data;
using BiblioBottle.Models;
using BiblioBottle.Repositories;
using BiblioBottle.Services;
using Microsoft.Data.Sqlite;

class Program
{
    private static Database _database = null!;
    private static ILibroRepository _libroRepo = null!;
    private static IUsuarioRepository _usuarioRepo = null!;
    private static IPrestamoRepository _prestamoRepo = null!;

    private static LibroService _libroService = null!;
    private static UsuarioService _usuarioService = null!;
    private static PrestamoService _prestamoService = null!;

    static void Main(string[] args)
    {
        InicializarPersistencia();
        ShowMainMenu();
    }

    // ==========================================
    // INICIALIZACIÓN DE SQLITE Y SERVICIOS (EV10)
    // ==========================================
    static void InicializarPersistencia()
    {
        _database = new Database();
        _database.Initialize();

        _libroRepo = new LibroRepository(_database);
        _usuarioRepo = new UsuarioRepository(_database);
        _prestamoRepo = new PrestamoRepository(_database);

        _libroService = new LibroService(_libroRepo);
        _usuarioService = new UsuarioService(_usuarioRepo);
        _prestamoService = new PrestamoService(_prestamoRepo, _libroRepo, _usuarioRepo);

        SembrarDatosInicialesSiEstaVacia();
    }

    static void SembrarDatosInicialesSiEstaVacia()
    {
        try
        {
            if (_libroService.ObtenerTotalLibros() == 0)
            {
                _libroService.AgregarLibro(new Libro(0, "978-0321125217", "Domain-Driven Design", "Eric Evans", 2003, "Arquitectura", true));
                _libroService.AgregarLibro(new Libro(0, "978-0132350884", "Clean Code", "Robert C. Martin", 2008, "Ingeniería", true));
                _libroService.AgregarLibro(new Libro(0, "978-0201616224", "The Pragmatic Programmer", "Andrew Hunt", 1999, "Desarrollo", true));
            }

            if (_usuarioService.ObtenerTotalUsuarios() == 0)
            {
                _usuarioService.AgregarUsuario(new Usuario(0, "1020304050", "Camila Restrepo", "camila@correo.com", true));
                _usuarioService.AgregarUsuario(new Usuario(0, "9876543210", "Andrés Morales", "3004567890", true));
                _usuarioService.AgregarUsuario(new Usuario(0, "1122334455", "Valentina Gómez", "valentina@correo.com", true));
            }

            if (_prestamoService.ObtenerTotalPrestamos() == 0)
            {
                _prestamoService.RegistrarPrestamo(2, 1, 7);
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine($"Aviso de restricción en base de datos inicial: {ex.Message}");
        }
    }

    static void DemostrarArrayVsList()
    {
        Console.Clear();
        Console.WriteLine("=== COMPARACIÓN: ARRAY VS LIST<T> ===\n");

        string[] titulosArray = new string[2];
        titulosArray[0] = "Domain-Driven Design";
        titulosArray[1] = "Clean Code";

        Console.WriteLine("1) Ejemplo con Array (tamaño fijo = 2):");
        foreach (string titulo in titulosArray)
        {
            Console.WriteLine($"   - {titulo}");
        }

        List<string> titulosLista = new List<string> { "Domain-Driven Design", "Clean Code" };
        titulosLista.Add("The Pragmatic Programmer");
        titulosLista.Remove("Clean Code");

        Console.WriteLine("\n2) Ejemplo con List<T> (dinámica, tras Add y Remove):");
        foreach (string titulo in titulosLista)
        {
            Console.WriteLine($"   - {titulo}");
        }

        Console.WriteLine("\nDiferencias clave:");
        Console.WriteLine("- Array: tamaño fijo en memoria; rápido por índice, pero agregar/quitar elementos exige crear otro arreglo.");
        Console.WriteLine("- List<T>: tamaño dinámico (Count, Add, Remove, Find/Where, Sort/OrderBy); más flexible para colecciones en memoria.");

        Pausar();
    }

    static void MostrarKpisGenerales()
    {
        Console.WriteLine("\n=== KPIs Y ESTADÍSTICAS DEL SISTEMA (SQLITE) ===");
        Console.WriteLine($"[Libros]    Total: {_libroService.ObtenerTotalLibros()} | Disponibles: {_libroService.ObtenerLibrosDisponibles()} | Prestados: {_libroService.ObtenerLibrosPrestados()}");
        Console.WriteLine($"[Usuarios]  Total: {_usuarioService.ObtenerTotalUsuarios()} | Activos: {_usuarioService.ObtenerUsuariosActivos()} | Inactivos: {_usuarioService.ObtenerUsuariosInactivos()}");
        Console.WriteLine($"[Préstamos] Total: {_prestamoService.ObtenerTotalPrestamos()} | Activos: {_prestamoService.ObtenerPrestamosActivos()} | Vencidos: {_prestamoService.ObtenerPrestamosVencidos()} | Devueltos: {_prestamoService.ObtenerPrestamosDevueltos()}");
        Console.WriteLine($"[Préstamos] Promedio días transcurridos: {_prestamoService.ObtenerPromedioDiasPrestamo():F1}");
        Console.WriteLine($"[BD SQLite] Archivo: {_database.DbPath}");
    }

    // ==========================================
    // MENÚ PRINCIPAL Y NAVEGACIÓN
    // ==========================================
    static void ShowMainMenu()
    {
        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ PRINCIPAL - BIBLIOBOTTLE (SQLITE) ===");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Préstamos");
            Console.WriteLine("4. Búsquedas y reportes");
            Console.WriteLine("5. Guardar / Cargar datos");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;

            switch (opcion)
            {
                case "1":
                    ShowBooksMenu();
                    break;
                case "2":
                    ShowUsersMenu();
                    break;
                case "3":
                    ShowLoansMenu();
                    break;
                case "4":
                    ShowSearchReportsMenu();
                    break;
                case "5":
                    ShowPersistenceMenu();
                    break;
                case "6":
                    salir = ConfirmExitAndSave();
                    break;
                default:
                    Console.WriteLine("\nOpción inválida. Intente de nuevo.");
                    Pausar();
                    break;
            }
        }
    }

    static bool ConfirmExitAndSave()
    {
        Console.Clear();
        Console.Write("¿Desea guardar los cambios antes de salir? (S/N): ");
        string respuesta = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();

        if (respuesta == "S")
        {
            Console.WriteLine($"Todos los cambios ya están persistidos en: {_database.DbPath}");
        }

        Console.WriteLine("\nSaliendo de la aplicación. ¡Hasta pronto!");
        return true;
    }

    static void Pausar()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? string.Empty).Trim();
            if (int.TryParse(texto, out int valor))
            {
                return valor;
            }
            Console.WriteLine("Entrada inválida. Ingrese un número entero.");
        }
    }

    // ==========================================
    // 1. MÓDULO DE LIBROS
    // ==========================================
    static void ShowBooksMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- GESTIÓN DE LIBROS ---");
            Console.WriteLine("1.1 Registrar libro");
            Console.WriteLine("1.2 Listar libros");
            Console.WriteLine("1.3 Ver detalle de libro (por ID/ISBN)");
            Console.WriteLine("1.4 Actualizar libro");
            Console.WriteLine("1.5 Eliminar libro");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;

            switch (opcion)
            {
                case "1.1":
                case "1":
                    RegisterBook();
                    break;
                case "1.2":
                case "2":
                    ListBooksMenu();
                    break;
                case "1.3":
                case "3":
                    ViewBookDetail();
                    break;
                case "1.4":
                case "4":
                    UpdateBookMenu();
                    break;
                case "1.5":
                case "5":
                    DeleteBook();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    Pausar();
                    break;
            }
        }
    }

    static void RegisterBook()
    {
        Console.Clear();
        Console.WriteLine("--> [Registrar libro en SQLite]");

        try
        {
            Console.Write("ISBN: ");
            string isbn = (Console.ReadLine() ?? string.Empty).Trim();

            Console.Write("Título: ");
            string titulo = (Console.ReadLine() ?? string.Empty).Trim();

            Console.Write("Autor: ");
            string autor = (Console.ReadLine() ?? string.Empty).Trim();

            int anio = LeerEntero("Año de publicación: ");

            Console.Write("Categoría: ");
            string categoria = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(categoria)) categoria = "General";

            var libro = new Libro(0, isbn, titulo, autor, anio, categoria, true);
            long idCreado = _libroService.AgregarLibro(libro);

            Console.WriteLine($"\nLibro registrado exitosamente con ID #{idCreado}.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine("\nError de base de datos: ya existe un libro registrado con ese ISBN o incumple una restricción.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al registrar libro: {ex.Message}");
        }

        Pausar();
    }

    static void ListBooksMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- LISTAR LIBROS ---");
            Console.WriteLine("1.2.1 Listar todos");
            Console.WriteLine("1.2.2 Listar disponibles");
            Console.WriteLine("1.2.3 Listar prestados");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;
            switch (opcion)
            {
                case "1.2.1":
                case "1":
                    ListBooksAll();
                    break;
                case "1.2.2":
                case "2":
                    ListBooksAvailable();
                    break;
                case "1.2.3":
                case "3":
                    ListBooksBorrowed();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción inválida.");
                    Pausar();
                    break;
            }
        }
    }

    static void ListBooksAll()
    {
        Console.Clear();
        Console.WriteLine("--> [Todos los libros ordenados por título]");
        foreach (Libro l in _libroService.OrdenarPorTitulo())
        {
            Console.WriteLine(l.ResumenCorto());
        }
        Pausar();
    }

    static void ListBooksAvailable()
    {
        Console.Clear();
        Console.WriteLine("--> [Libros disponibles]");
        foreach (Libro l in _libroService.ObtenerTodos())
        {
            if (l.Disponible) Console.WriteLine(l.ResumenCorto());
        }
        Pausar();
    }

    static void ListBooksBorrowed()
    {
        Console.Clear();
        Console.WriteLine("--> [Libros prestados]");
        foreach (Libro l in _libroService.ObtenerTodos())
        {
            if (!l.Disponible) Console.WriteLine(l.ResumenCorto());
        }
        Pausar();
    }

    static void ViewBookDetail()
    {
        Console.Clear();
        Console.WriteLine("--> [Ver detalle de libro]");
        Console.Write("Ingrese ISBN o deje vacío para ver todos ordenados por año: ");
        string criterio = Console.ReadLine() ?? string.Empty;

        var lista = string.IsNullOrWhiteSpace(criterio)
            ? _libroService.OrdenarPorAnio()
            : _libroService.BuscarPorIsbn(criterio);

        foreach (Libro l in lista)
        {
            Console.WriteLine();
            Console.WriteLine(l.DetalleCompleto());
        }
        Pausar();
    }

    static void UpdateBookMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR LIBRO ---");
            Console.WriteLine("1.4.1 Editar título");
            Console.WriteLine("1.4.2 Editar autor");
            Console.WriteLine("1.4.3 Editar año / categoría");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;
            switch (opcion)
            {
                case "1.4.1":
                case "1":
                    EditBookTitle();
                    break;
                case "1.4.2":
                case "2":
                    EditBookAuthor();
                    break;
                case "1.4.3":
                case "3":
                    EditBookYearCategory();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción inválida.");
                    Pausar();
                    break;
            }
        }
    }

    static void EditBookTitle()
    {
        Console.Clear();
        int id = LeerEntero("Ingrese el ID del libro a editar: ");
        Libro? libro = _libroService.ObtenerPorId(id);
        if (libro == null)
        {
            Console.WriteLine("Libro no encontrado.");
            Pausar();
            return;
        }

        Console.Write($"Nuevo título (actual: {libro.Titulo}): ");
        string nuevoTitulo = (Console.ReadLine() ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(nuevoTitulo))
        {
            libro.Titulo = nuevoTitulo;
            _libroService.ActualizarLibro(libro);
            Console.WriteLine("Título actualizado en SQLite.");
        }
        Pausar();
    }

    static void EditBookAuthor()
    {
        Console.Clear();
        int id = LeerEntero("Ingrese el ID del libro a editar: ");
        Libro? libro = _libroService.ObtenerPorId(id);
        if (libro == null)
        {
            Console.WriteLine("Libro no encontrado.");
            Pausar();
            return;
        }

        Console.Write($"Nuevo autor (actual: {libro.Autor}): ");
        string nuevoAutor = (Console.ReadLine() ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(nuevoAutor))
        {
            libro.Autor = nuevoAutor;
            _libroService.ActualizarLibro(libro);
            Console.WriteLine("Autor actualizado en SQLite.");
        }
        Pausar();
    }

    static void EditBookYearCategory()
    {
        Console.Clear();
        int id = LeerEntero("Ingrese el ID del libro a editar: ");
        Libro? libro = _libroService.ObtenerPorId(id);
        if (libro == null)
        {
            Console.WriteLine("Libro no encontrado.");
            Pausar();
            return;
        }

        int nuevoAnio = LeerEntero($"Nuevo año (actual: {libro.Anio}): ");
        Console.Write($"Nueva categoría (actual: {libro.Categoria}): ");
        string nuevaCategoria = (Console.ReadLine() ?? string.Empty).Trim();

        libro.Anio = nuevoAnio;
        if (!string.IsNullOrWhiteSpace(nuevaCategoria))
        {
            libro.Categoria = nuevaCategoria;
        }

        _libroService.ActualizarLibro(libro);
        Console.WriteLine("Año y categoría actualizados en SQLite.");
        Pausar();
    }

    static void DeleteBook()
    {
        Console.Clear();
        Console.WriteLine("--> [Eliminar libro en SQLite]");
        int id = LeerEntero("Ingrese el ID del libro a eliminar: ");

        try
        {
            bool eliminado = _libroService.EliminarLibro(id);
            Console.WriteLine(eliminado
                ? "Libro eliminado de la base de datos."
                : "No se pudo eliminar el libro (verifique ID o si está prestado).");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine("No se puede eliminar el libro porque tiene préstamos asociados en la base de datos.");
        }
        Pausar();
    }

    // ==========================================
    // 2. MÓDULO DE USUARIOS
    // ==========================================
    static void ShowUsersMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- GESTIÓN DE USUARIOS ---");
            Console.WriteLine("2.1 Registrar usuario");
            Console.WriteLine("2.2 Listar usuarios");
            Console.WriteLine("2.3 Ver detalle de usuario");
            Console.WriteLine("2.4 Actualizar usuario");
            Console.WriteLine("2.5 Eliminar usuario");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;

            switch (opcion)
            {
                case "2.1":
                case "1":
                    RegisterUser();
                    break;
                case "2.2":
                case "2":
                    ListUsers();
                    break;
                case "2.3":
                case "3":
                    ViewUserDetail();
                    break;
                case "2.4":
                case "4":
                    UpdateUserMenu();
                    break;
                case "2.5":
                case "5":
                    DeleteUser();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    Pausar();
                    break;
            }
        }
    }

    static void RegisterUser()
    {
        Console.Clear();
        Console.WriteLine("--> [Registrar usuario en SQLite]");

        try
        {
            Console.Write("Documento: ");
            string documento = (Console.ReadLine() ?? string.Empty).Trim();

            Console.Write("Nombre completo: ");
            string nombre = (Console.ReadLine() ?? string.Empty).Trim();

            Console.Write("Contacto (correo o teléfono): ");
            string contacto = (Console.ReadLine() ?? string.Empty).Trim();

            var usuario = new Usuario(0, documento, nombre, contacto, true);
            long idCreado = _usuarioService.AgregarUsuario(usuario);

            Console.WriteLine($"\nUsuario registrado exitosamente con ID #{idCreado}.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine("\nError de base de datos: ya existe un usuario con ese documento o incumple una restricción.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al registrar usuario: {ex.Message}");
        }

        Pausar();
    }

    static void ListUsers()
    {
        Console.Clear();
        Console.WriteLine("--> [Usuarios ordenados por nombre]");
        foreach (Usuario u in _usuarioService.OrdenarPorNombre())
        {
            Console.WriteLine(u.ResumenCorto());
        }
        Pausar();
    }

    static void ViewUserDetail()
    {
        Console.Clear();
        Console.WriteLine("--> [Detalle de usuarios]");
        foreach (Usuario u in _usuarioService.ObtenerTodos())
        {
            Console.WriteLine();
            Console.WriteLine(u.DetalleCompleto());
        }
        Pausar();
    }

    static void UpdateUserMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR USUARIO ---");
            Console.WriteLine("2.4.1 Editar nombre");
            Console.WriteLine("2.4.2 Editar contacto");
            Console.WriteLine("2.4.3 Activar / desactivar");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;
            switch (opcion)
            {
                case "2.4.1":
                case "1":
                    EditUserName();
                    break;
                case "2.4.2":
                case "2":
                    EditUserContact();
                    break;
                case "2.4.3":
                case "3":
                    ToggleUserActiveStatus();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción inválida.");
                    Pausar();
                    break;
            }
        }
    }

    static void EditUserName()
    {
        Console.Clear();
        int id = LeerEntero("Ingrese el ID del usuario: ");
        Usuario? usuario = _usuarioService.ObtenerPorId(id);
        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            Pausar();
            return;
        }

        Console.Write($"Nuevo nombre (actual: {usuario.Nombre}): ");
        string nuevoNombre = (Console.ReadLine() ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(nuevoNombre))
        {
            usuario.Nombre = nuevoNombre;
            _usuarioService.ActualizarUsuario(usuario);
            Console.WriteLine("Nombre actualizado en SQLite.");
        }
        Pausar();
    }

    static void EditUserContact()
    {
        Console.Clear();
        int id = LeerEntero("Ingrese el ID del usuario: ");
        Usuario? usuario = _usuarioService.ObtenerPorId(id);
        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            Pausar();
            return;
        }

        Console.Write($"Nuevo contacto (actual: {usuario.Contacto}): ");
        string nuevoContacto = (Console.ReadLine() ?? string.Empty).Trim();
        usuario.Contacto = nuevoContacto;
        _usuarioService.ActualizarUsuario(usuario);
        Console.WriteLine("Contacto actualizado en SQLite.");
        Pausar();
    }

    static void ToggleUserActiveStatus()
    {
        Console.Clear();
        int id = LeerEntero("Ingrese el ID del usuario: ");
        Usuario? usuario = _usuarioService.ObtenerPorId(id);
        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            Pausar();
            return;
        }

        usuario.Activo = !usuario.Activo;
        _usuarioService.ActualizarUsuario(usuario);
        Console.WriteLine($"Estado actualizado. Nuevo estado activo: {usuario.Activo}");
        Pausar();
    }

    static void DeleteUser()
    {
        Console.Clear();
        Console.WriteLine("--> [Eliminar usuario en SQLite]");
        int id = LeerEntero("Ingrese el ID del usuario a eliminar: ");

        bool tienePrestamosActivos = false;
        foreach (Prestamo p in _prestamoService.ObtenerTodos())
        {
            if (p.UsuarioId == id && p.Estado == EstadoPrestamo.Activo)
            {
                tienePrestamosActivos = true;
                break;
            }
        }

        try
        {
            bool eliminado = _usuarioService.EliminarUsuario(id, tienePrestamosActivos);
            Console.WriteLine(eliminado
                ? "Usuario eliminado de la base de datos."
                : "No se pudo eliminar el usuario.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine("No se puede eliminar el usuario porque tiene préstamos registrados.");
        }
        Pausar();
    }

    // ==========================================
    // 3. MÓDULO DE PRÉSTAMOS
    // ==========================================
    static void ShowLoansMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- GESTIÓN DE PRÉSTAMOS ---");
            Console.WriteLine("3.1 Crear préstamo");
            Console.WriteLine("3.2 Listar préstamos");
            Console.WriteLine("3.3 Ver detalle de préstamo");
            Console.WriteLine("3.4 Registrar devolución");
            Console.WriteLine("3.5 Eliminar préstamo");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;

            switch (opcion)
            {
                case "3.1":
                case "1":
                    CreateLoan();
                    break;
                case "3.2":
                case "2":
                    ListLoansMenu();
                    break;
                case "3.3":
                case "3":
                    ViewLoanDetail();
                    break;
                case "3.4":
                case "4":
                    RegisterReturn();
                    break;
                case "3.5":
                case "5":
                    DeleteLoan();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    Pausar();
                    break;
            }
        }
    }

    static void CreateLoan()
    {
        Console.Clear();
        Console.WriteLine("--> [Crear préstamo con transacción SQLite]");

        int libroId = LeerEntero("ID del libro: ");
        int usuarioId = LeerEntero("ID del usuario: ");
        int dias = LeerEntero("Días de préstamo: ");

        try
        {
            long nuevoId = _prestamoService.RegistrarPrestamo(libroId, usuarioId, dias);
            Console.WriteLine($"\nPréstamo #{nuevoId} registrado y libro marcado como no disponible (transacción confirmada).");
        }
        catch (LibroNoDisponibleException ex)
        {
            Console.WriteLine($"\nRegla de negocio: {ex.Message}");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine("\nError de integridad en SQLite: verifique que el libro y el usuario existan.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al crear préstamo: {ex.Message}");
        }

        Pausar();
    }

    static void ListLoansMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- LISTAR PRÉSTAMOS ---");
            Console.WriteLine("3.2.1 Todos");
            Console.WriteLine("3.2.2 Activos");
            Console.WriteLine("3.2.3 Cerrados (devueltos)");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;
            switch (opcion)
            {
                case "3.2.1":
                case "1":
                    ListLoansAll();
                    break;
                case "3.2.2":
                case "2":
                    ListLoansActive();
                    break;
                case "3.2.3":
                case "3":
                    ListLoansClosed();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción inválida.");
                    Pausar();
                    break;
            }
        }
    }

    static void ListLoansAll()
    {
        Console.Clear();
        Console.WriteLine("--> [Préstamos ordenados por fecha límite]");
        foreach (Prestamo p in _prestamoService.OrdenarPorFechaLimite())
        {
            Console.WriteLine(p.ResumenCorto());
        }
        Pausar();
    }

    static void ListLoansActive()
    {
        Console.Clear();
        Console.WriteLine("--> [Préstamos activos]");
        foreach (Prestamo p in _prestamoService.BuscarPorEstado(EstadoPrestamo.Activo))
        {
            Console.WriteLine(p.ResumenCorto());
        }
        Pausar();
    }

    static void ListLoansClosed()
    {
        Console.Clear();
        Console.WriteLine("--> [Préstamos devueltos]");
        foreach (Prestamo p in _prestamoService.BuscarPorEstado(EstadoPrestamo.Devuelto))
        {
            Console.WriteLine(p.ResumenCorto());
        }
        Pausar();
    }

    static void ViewLoanDetail()
    {
        Console.Clear();
        Console.WriteLine("--> [Detalle de préstamos]");
        foreach (Prestamo p in _prestamoService.ObtenerTodos())
        {
            Console.WriteLine();
            Console.WriteLine(p.DetalleCompleto());
        }
        Pausar();
    }

    static void RegisterReturn()
    {
        Console.Clear();
        Console.WriteLine("--> [Registrar devolución con transacción SQLite]");
        int prestamoId = LeerEntero("ID del préstamo a devolver: ");

        try
        {
            bool ok = _prestamoService.RegistrarDevolucion(prestamoId);
            Console.WriteLine(ok
                ? "\nDevolución registrada y libro marcado como disponible nuevamente (transacción confirmada)."
                : "\nNo se pudo registrar la devolución (verifique el ID o si ya estaba devuelto).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al registrar devolución: {ex.Message}");
        }

        Pausar();
    }

    static void DeleteLoan()
    {
        Console.Clear();
        Console.WriteLine("--> [Eliminar préstamo]");
        int id = LeerEntero("ID del préstamo a eliminar: ");

        try
        {
            bool eliminado = _prestamoService.EliminarPrestamo(id);
            Console.WriteLine(eliminado
                ? "Préstamo eliminado de la base de datos."
                : "Préstamo no encontrado.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar préstamo: {ex.Message}");
        }

        Pausar();
    }

    // ==========================================
    // 4. MÓDULO DE BÚSQUEDAS Y REPORTES
    // ==========================================
    static void ShowSearchReportsMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- BÚSQUEDAS Y REPORTES ---");
            Console.WriteLine("4.1 Buscar libro (título / autor)");
            Console.WriteLine("4.2 Buscar usuario (nombre / documento)");
            Console.WriteLine("4.3 Reportes y KPIs");
            Console.WriteLine("4.4 Comparación Array vs List<T>");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;

            switch (opcion)
            {
                case "4.1":
                case "1":
                    SearchBook();
                    break;
                case "4.2":
                case "2":
                    SearchUser();
                    break;
                case "4.3":
                case "3":
                    ReportsMenu();
                    break;
                case "4.4":
                case "4":
                    DemostrarArrayVsList();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    Pausar();
                    break;
            }
        }
    }

    static void SearchBook()
    {
        Console.Clear();
        Console.Write("Ingrese título o autor a buscar: ");
        string texto = Console.ReadLine() ?? string.Empty;

        var porTitulo = _libroService.BuscarPorTitulo(texto);
        var porAutor = _libroService.BuscarPorAutor(texto);

        Console.WriteLine("\n--- Resultados por título ---");
        foreach (Libro l in porTitulo) Console.WriteLine(l.ResumenCorto());

        Console.WriteLine("\n--- Resultados por autor ---");
        foreach (Libro l in porAutor) Console.WriteLine(l.ResumenCorto());

        Pausar();
    }

    static void SearchUser()
    {
        Console.Clear();
        Console.Write("Ingrese nombre o documento a buscar: ");
        string texto = Console.ReadLine() ?? string.Empty;

        var porNombre = _usuarioService.BuscarPorNombre(texto);
        var porDocumento = _usuarioService.BuscarPorDocumento(texto);

        Console.WriteLine("\n--- Resultados por nombre ---");
        foreach (Usuario u in porNombre) Console.WriteLine(u.ResumenCorto());

        Console.WriteLine("\n--- Resultados por documento ---");
        foreach (Usuario u in porDocumento) Console.WriteLine(u.ResumenCorto());

        Pausar();
    }

    static void ReportsMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- REPORTES Y KPIs ---");
            Console.WriteLine("1. Préstamos por usuario");
            Console.WriteLine("2. Préstamos por libro");
            Console.WriteLine("3. Préstamos vencidos");
            Console.WriteLine("4. Resumen general y KPIs");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;
            switch (opcion)
            {
                case "1":
                    ReportByUser();
                    break;
                case "2":
                    ReportByBook();
                    break;
                case "3":
                    ReportOverdue();
                    break;
                case "4":
                    ReportSummary();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción inválida.");
                    Pausar();
                    break;
            }
        }
    }

    static void ReportByUser()
    {
        Console.Clear();
        var prestamos = _prestamoService.ObtenerTodos();
        foreach (Usuario u in _usuarioService.ObtenerTodos())
        {
            int count = 0;
            foreach (Prestamo p in prestamos)
            {
                if (p.UsuarioId == u.Id) count++;
            }
            Console.WriteLine($"{u.ResumenCorto()} -> Préstamos asociados: {count}");
        }
        Pausar();
    }

    static void ReportByBook()
    {
        Console.Clear();
        var prestamos = _prestamoService.ObtenerTodos();
        foreach (Libro l in _libroService.ObtenerTodos())
        {
            int count = 0;
            foreach (Prestamo p in prestamos)
            {
                if (p.LibroId == l.Id) count++;
            }
            Console.WriteLine($"{l.ResumenCorto()} -> Préstamos asociados: {count}");
        }
        Pausar();
    }

    static void ReportOverdue()
    {
        Console.Clear();
        Console.WriteLine("--> [Préstamos vencidos]");
        foreach (Prestamo p in _prestamoService.ObtenerTodos())
        {
            if (p.EstaVencido() || p.Estado == EstadoPrestamo.Vencido)
            {
                Console.WriteLine(p.DetalleCompleto());
            }
        }
        Pausar();
    }

    static void ReportSummary()
    {
        Console.Clear();
        MostrarKpisGenerales();
        Pausar();
    }

    // ==========================================
    // 5. MÓDULO DE PERSISTENCIA
    // ==========================================
    static void ShowPersistenceMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("--- GUARDAR / CARGAR DATOS ---");
            Console.WriteLine("5.1 Guardar datos");
            Console.WriteLine("5.2 Cargar datos");
            Console.WriteLine("5.3 Reiniciar datos (vaciar todo)");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine() ?? string.Empty;

            switch (opcion)
            {
                case "5.1":
                case "1":
                    SaveData();
                    break;
                case "5.2":
                case "2":
                    LoadData();
                    break;
                case "5.3":
                case "3":
                    ConfirmResetData();
                    break;
                case "0":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    Pausar();
                    break;
            }
        }
    }

    static void SaveData()
    {
        Console.Clear();
        Console.WriteLine("--> [Guardar datos]");
        Console.WriteLine($"Persistencia activa en SQLite: {_database.DbPath}");
        Pausar();
    }

    static void LoadData()
    {
        Console.Clear();
        Console.WriteLine("--> [Cargar datos]");
        Console.WriteLine($"Libros en BD: {_libroService.ObtenerTotalLibros()} | Usuarios en BD: {_usuarioService.ObtenerTotalUsuarios()} | Préstamos en BD: {_prestamoService.ObtenerTotalPrestamos()}");
        Pausar();
    }

    static void ConfirmResetData()
    {
        Console.Clear();
        Console.WriteLine("--> [Reiniciar datos]");
        Console.Write("¿Está seguro de vaciar todos los datos de la base de datos? (S/N): ");
        string respuesta = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();

        if (respuesta == "S")
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                DELETE FROM prestamos;
                DELETE FROM libros;
                DELETE FROM usuarios;
            ";
            command.ExecuteNonQuery();
            Console.WriteLine("Todos los registros de la base de datos SQLite han sido eliminados.");
        }
        else
        {
            Console.WriteLine("Operación cancelada.");
        }
        Pausar();
    }
}