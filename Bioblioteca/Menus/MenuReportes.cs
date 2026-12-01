using System;
using BibliotecaElCarlitos.Services;

namespace BibliotecaElCarlitos.Menus
{
    public static class MenuReportes
    {
        public static void ShowSearchReportsMenu(LibroService libroService, UsuarioService usuarioService, PrestamoService prestamoService)
        {
            string? opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("4) Menú de Búsquedas y Reportes");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("1. Buscar libro");
                Console.WriteLine("2. Buscar usuario");
                Console.WriteLine("3. Reporte general");
                Console.WriteLine("0. Volver al menú principal");
                Console.WriteLine("-----------------------------");
                Console.Write("Selecciona una opción (0-3): ");

                opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1": SearchBook(libroService); break;
                    case "2": SearchUser(usuarioService); break;
                    case "3": ReportSummary(libroService, usuarioService, prestamoService); break;
                    case "0": break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        Consola.Pausa();
                        break;
                }
            } while (opcion != "0");
        }

        private static void SearchBook(LibroService libroService)
        {
            Consola.Titulo("4.1) Buscar libro");
            string criterio = Consola.LeerTexto("Ingrese ISBN, título o autor a buscar: ");
            var resultados = libroService.BuscarLibros(criterio);

            Console.WriteLine($"\nCoincidencias para '{criterio}': {resultados.Count}");
            foreach (var l in resultados)
                Console.WriteLine($"  * {l.DetalleCompleto()}");
            Consola.Pausa();
        }

        private static void SearchUser(UsuarioService usuarioService)
        {
            Consola.Titulo("4.2) Buscar usuario");
            string criterio = Consola.LeerTexto("Ingrese documento o nombre del usuario: ");
            var resultados = usuarioService.BuscarUsuarios(criterio);

            Console.WriteLine($"\nCoincidencias para '{criterio}': {resultados.Count}");
            foreach (var u in resultados)
                Console.WriteLine($"  * {u.DetalleCompleto()}");
            Consola.Pausa();
        }

        private static void ReportSummary(LibroService libroService, UsuarioService usuarioService, PrestamoService prestamoService)
        {
            Consola.Titulo("4.3) Reporte general");

            Console.WriteLine("LIBROS");
            Console.WriteLine($"  Total: {libroService.ObtenerTotalLibros()} | Disponibles: {libroService.ObtenerLibrosDisponibles()} | Prestados: {libroService.ObtenerLibrosPrestados()}");

            Console.WriteLine("\nUSUARIOS");
            Console.WriteLine($"  Total: {usuarioService.ObtenerTotalUsuarios()} | Activos: {usuarioService.ObtenerUsuariosActivos()} | Inactivos: {usuarioService.ObtenerUsuariosInactivos()}");

            Console.WriteLine("\nPRÉSTAMOS");
            Console.WriteLine($"  Total: {prestamoService.ObtenerTotalPrestamos()} | Activos: {prestamoService.ObtenerPrestamosActivos()} | Devueltos: {prestamoService.ObtenerPrestamosDevueltos()} | Vencidos: {prestamoService.ObtenerPrestamosVencidos()}");
            Console.WriteLine($"  Promedio de días de préstamo: {prestamoService.ObtenerPromedioDiasPrestamo():0.0}");

            Consola.Pausa();
        }
    }
}