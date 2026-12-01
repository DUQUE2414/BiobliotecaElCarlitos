using System;
using System.Collections.Generic;
using System.IO;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
using BibliotecaElCarlitos.Repositories;

namespace BibliotecaElCarlitos.Services
{
    public static class PruebaKpis
    {
        public static void EjecutarSimulacionKpis()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("    DEMOSTRACIÓN DE KPIS Y SERVICIOS    ");
            Console.WriteLine("========================================\n");

            string tempDbPath = Path.Combine(Path.GetTempPath(), $"kpi_sim_{Guid.NewGuid():N}.db");
            var database = new Database();
            database.Initialize();

            ILibroRepository libroRepo = new LibroRepository(database);
            IUsuarioRepository usuarioRepo = new UsuarioRepository(database);
            IPrestamoRepository prestamoRepo = new PrestamoRepository(database);

            var libroService = new LibroService(libroRepo);
            var usuarioService = new UsuarioService(usuarioRepo);
            var prestamoService = new PrestamoService(prestamoRepo);

            string sufijo = Guid.NewGuid().ToString("N")[..6];
            Libro libro1 = new Libro($"Cien Años de Soledad [{sufijo}]", "Gabriel García Márquez", "Novela", 1967);
            Libro libro2 = new Libro($"Don Quijote de la Mancha [{sufijo}]", "Miguel de Cervantes", "Clásico", 1605);
            libroService.AgregarLibro(libro1);
            libroService.AgregarLibro(libro2);

            Usuario usuario1 = new Usuario($"U-{sufijo}-1", "Carlos Pérez", "3001234567");
            Usuario usuario2 = new Usuario($"U-{sufijo}-2", "Ana Gómez", "3109876543");
            usuarioService.AgregarUsuario(usuario1);
            usuarioService.AgregarUsuario(usuario2);

            string codigoPrestamo = $"P-{sufijo[..4].ToUpper()}";
            prestamoService.RegistrarPrestamoTransaccional(
                database,
                codigoPrestamo,
                libro1.Isbn,
                usuario1.Documento,
                DateTime.Now.AddDays(-15));

            Console.WriteLine("--- KPI'S DE LIBROS ---");
            Console.WriteLine($"- Total de libros registrados : {libroService.ObtenerTotalLibros()}");
            Console.WriteLine($"- Libros disponibles          : {libroService.ObtenerLibrosDisponibles()}");
            Console.WriteLine($"- Libros prestados            : {libroService.ObtenerLibrosPrestados()}\n");

            Console.WriteLine("--- PRUEBA DE ELIMINACIÓN DE LIBRO ---");
            Console.WriteLine($"- Total antes de eliminar     : {libroService.ObtenerTotalLibros()}");
            bool eliminado = libroService.EliminarLibroPorIsbn(libro2.Isbn);
            Console.WriteLine($"- Eliminar '{libro2.TituloLibro}' ({libro2.Isbn}): {(eliminado ? "Eliminado" : "No encontrado")}");
            Console.WriteLine($"- Total después de eliminar   : {libroService.ObtenerTotalLibros()}\n");

            Console.WriteLine("--- KPI'S DE USUARIOS ---");
            Console.WriteLine($"- Total de usuarios           : {usuarioService.ObtenerTotalUsuarios()}");
            Console.WriteLine($"- Usuarios activos            : {usuarioService.ObtenerUsuariosActivos()}");
            Console.WriteLine($"- Usuarios inactivos          : {usuarioService.ObtenerUsuariosInactivos()}\n");

            Console.WriteLine("--- KPI'S DE PRÉSTAMOS ---");
            Console.WriteLine($"- Total de préstamos          : {prestamoService.ObtenerTotalPrestamos()}");
            Console.WriteLine($"- Préstamos activos           : {prestamoService.ObtenerPrestamosActivos()}");
            Console.WriteLine($"- Préstamos vencidos (>14d)   : {prestamoService.ObtenerPrestamosVencidos()}");
            Console.WriteLine($"- Promedio días de préstamo   : {prestamoService.ObtenerPromedioDiasPrestamo():0.0} días\n");

            Console.WriteLine("--- BÚSQUEDAS Y ORDENACIONES ---");
            var encontrados = libroService.BuscarLibros(sufijo);
            Console.WriteLine($"- Libros que coinciden con '{sufijo}': {encontrados.Count}");

            var ordenadosPorAnio = libroService.OrdenarPorAnio();
            Console.WriteLine("- Libros ordenados por año:");
            foreach (var l in ordenadosPorAnio)
            {
                Console.WriteLine($"  * {l.AnioPublicacion} - {l.TituloLibro}");
            }
            Console.WriteLine();

            MostrarComparacionArrayVsList();

            if (File.Exists(tempDbPath))
            {
                File.Delete(tempDbPath);
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú principal...");
            Console.ReadKey(true);
        }

        private static void MostrarComparacionArrayVsList()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  COMPARACIÓN TÉCNICA: ARRAY VS LIST    ");
            Console.WriteLine("========================================");

            Libro[] arrayLibros = new Libro[1];
            arrayLibros[0] = new Libro("Libro A", "Autor A", "Categoría A", 2020);

            List<Libro> listaLibros = new List<Libro>();
            listaLibros.Add(new Libro("Libro A", "Autor A", "Categoría A", 2020));
            listaLibros.Add(new Libro("Libro B", "Autor B", "Categoría B", 2021));

            Console.WriteLine("1. ARRAY:");
            Console.WriteLine("   - Posee un tamaño FIJO definido al instanciarse.");
            Console.WriteLine("   - No se pueden añadir nuevos elementos si se llena el límite.");
            Console.WriteLine("\n2. LIST<T> (Lista Dinámica):");
            Console.WriteLine("   - Su tamaño es DINÁMICO y se expande o reduce automáticamente.");
            Console.WriteLine($"   - Elementos actuales en la List de prueba: {listaLibros.Count}");
            Console.WriteLine("   - Contiene métodos integrados muy potentes como .Where(), .OrderBy(), .Remove(), etc.");
            Console.WriteLine("========================================");
        }
    }
}