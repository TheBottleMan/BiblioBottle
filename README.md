# BiblioBottle - Sistema de Gestión de Biblioteca (`v1.1.0`)

**Programa:** Tecnólogo en Análisis y Desarrollo de Software (ADSO) - SENA  
**Ficha:** 3412768  
**Evidencia:** `EV10` - Persistencia de datos con SQLite, Patrón Repositorio y Transacciones en C# (.NET 10)  

---

## 📋 Descripción del proyecto

**BiblioBottle** es una aplicación de consola desarrollada en **C# (.NET 10)** para administrar el catálogo de libros, el registro de usuarios y el control de préstamos y devoluciones de una biblioteca.

En esta versión (`v1.1.0`), el sistema evoluciona de listas en memoria a **persistencia relacional en SQLite** mediante `Microsoft.Data.Sqlite`, implementando una arquitectura desacoplada por capas, consultas SQL parametrizadas, manejo controlado de excepciones y operaciones atómicas con transacciones.

---

## 🏗️ Arquitectura y estructura del proyecto

```text
BiblioBottle/
├── Data/
│   └── Database.cs                     # Configuración de conexión SQLite y creación del esquema (STRICT)
├── Models/
│   ├── EstadoPrestamo.cs               # Enumeración de estados (Activo, Devuelto, Vencido)
│   ├── Libro.cs                        # Entidad de catálogo bibliográfico
│   ├── Prestamo.cs                     # Entidad de préstamo y cálculo de vencimiento
│   └── Usuario.cs                      # Entidad de lector/usuario
├── Repositories/
│   ├── ILibroRepository.cs             # Contrato CRUD y consultas para libros
│   ├── LibroRepository.cs              # Implementación SQLite parametrizada de libros
│   ├── IUsuarioRepository.cs           # Contrato CRUD y consultas para usuarios
│   ├── UsuarioRepository.cs            # Implementación SQLite parametrizada de usuarios
│   ├── IPrestamoRepository.cs          # Contrato CRUD y transacciones de préstamos
│   └── PrestamoRepository.cs           # Implementación SQLite con transacciones atómicas
├── Services/
│   ├── LibroNoDisponibleException.cs   # Excepción personalizada de regla de negocio
│   ├── LibroService.cs                 # Lógica de negocio, búsquedas y KPIs de libros
│   ├── UsuarioService.cs               # Lógica de negocio y KPIs de usuarios
│   └── PrestamoService.cs              # Validaciones y flujo de préstamos/devoluciones
├── BiblioBottle.csproj                 # Dependencias del proyecto (Microsoft.Data.Sqlite)
└── Program.cs                          # Interfaz de menú en consola e inyección de dependencias