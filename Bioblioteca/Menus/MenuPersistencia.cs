using System;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.Services;

namespace BibliotecaElCarlitos.Menus
{
    public static class MenuPersistencia
    {
        public static void ShowPersistenceMenu(Database database, LibroService libroService, UsuarioService usuarioService, PrestamoService prestamoService)
        {
            string? opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("5) Menú de Persistencia SQLite");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("1. Ver estado y ruta de SQLite");
                Console.WriteLine("2. Verificar / inicializar tablas");
                Console.WriteLine("0. Volver al menú principal");
                Console.WriteLine("-----------------------------");
                Console.Write("Selecciona una opción (0-2): ");

                opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1": MostrarEstado(database, libroService, usuarioService, prestamoService); break;
                    case "2":
                        database.Initialize();
                        Console.WriteLine("\nTablas verificadas/creadas correctamente en SQLite.");
                        Consola.Pausa();
                        break;
                    case "0": break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        Consola.Pausa();
                        break;
                }
            } while (opcion != "0");
        }

        private static void MostrarEstado(Database database, LibroService libroService, UsuarioService usuarioService, PrestamoService prestamoService)
        {
            Consola.Titulo("5.1) Estado de la base de datos SQLite");
            Console.WriteLine($"Archivo: {database.DbPath}\n");

            Console.WriteLine($"--- LIBROS ({libroService.ObtenerTotalLibros()}) ---");
            foreach (var l in libroService.ObtenerTodos())
                Console.WriteLine($"  {l.DetalleCompleto()}");

            Console.WriteLine($"\n--- USUARIOS ({usuarioService.ObtenerTotalUsuarios()}) ---");
            foreach (var u in usuarioService.ObtenerTodos())
                Console.WriteLine($"  {u.DetalleCompleto()}");

            Console.WriteLine($"\n--- PRÉSTAMOS ({prestamoService.ObtenerTotalPrestamos()}) ---");
            foreach (var p in prestamoService.ObtenerTodos())
                Console.WriteLine($"  {p.ResumenCorto()}");

            Consola.Pausa();
        }
    }
}