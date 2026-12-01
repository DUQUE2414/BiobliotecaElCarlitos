using System;
using System.Text;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.Menus;
using BibliotecaElCarlitos.Repositories;
using BibliotecaElCarlitos.Services;
using BibliotecaElCarlitos.Testing;

namespace BibliotecaElCarlitos.Menus
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var database = new Database();
            database.Initialize();

            ILibroRepository libroRepo = new LibroRepository(database);
            IUsuarioRepository usuarioRepo = new UsuarioRepository(database);
            IPrestamoRepository prestamoRepo = new PrestamoRepository(database);

            var libroService = new LibroService(libroRepo);
            var usuarioService = new UsuarioService(usuarioRepo);
            var prestamoService = new PrestamoService(prestamoRepo);

            ShowMainMenu(database, libroService, usuarioService, prestamoService);
        }

        static void ShowMainMenu(
            Database database,
            LibroService libroService,
            UsuarioService usuarioService,
            PrestamoService prestamoService)
        {
            string? opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("Menu Principal");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("1. Libros");
                Console.WriteLine("2. Usuarios");
                Console.WriteLine("3. Préstamos");
                Console.WriteLine("4. Búsquedas y reportes");
                Console.WriteLine("5. Guardar / Cargar datos");
                Console.WriteLine("6. Ver Testing POO");
                Console.WriteLine("7. Ver Testing KPIs");
                Console.WriteLine("0. Salir");
                Console.WriteLine("-----------------------------");
                Console.Write("Selecciona una opción (0-7): ");

                opcion = Console.ReadLine()?.Trim();

                try
                {
                    switch (opcion)
                    {
                        case "1": MenuLibros.ShowBooksMenu(libroService, prestamoService); break;
                        case "2": MenuUsuarios.ShowUsersMenu(usuarioService, prestamoService); break;
                        case "3": MenuPrestamos.ShowLoansMenu(database, prestamoService, libroService); break;
                        case "4": MenuReportes.ShowSearchReportsMenu(libroService, usuarioService, prestamoService); break;
                        case "5": MenuPersistencia.ShowPersistenceMenu(database, libroService, usuarioService, prestamoService); break;
                        case "6": PooTesting.EjecutarPruebasEvidencia(); break;
                        case "7": PruebaKpis.EjecutarSimulacionKpis(); break;
                        case "0":
                            Console.WriteLine("\nSaliendo del sistema. ¡Hasta pronto!");
                            break;
                        default:
                            Console.WriteLine("\nOpción no válida. Presione una tecla...");
                            Console.ReadKey(true);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError controlado: {ex.Message}");
                    Consola.Pausa();
                }
            } while (opcion != "0");
        }
    }
}