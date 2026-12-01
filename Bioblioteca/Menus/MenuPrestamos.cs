using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
using BibliotecaElCarlitos.Services;

namespace BibliotecaElCarlitos.Menus
{
    public static class MenuPrestamos
    {
        public static void ShowLoansMenu(Database database, PrestamoService prestamoService, LibroService libroService)
        {
            string? opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("3) Menú de Préstamos");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("1. Crear préstamo");
                Console.WriteLine("2. Listar préstamos");
                Console.WriteLine("3. Registrar devolución");
                Console.WriteLine("4. Ver detalle de préstamo");
                Console.WriteLine("5. Eliminar préstamo");
                Console.WriteLine("0. Volver al menú principal");
                Console.WriteLine("-----------------------------");
                Console.Write("Selecciona una opción (0-5): ");

                opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1": CreateLoan(database, prestamoService); break;
                    case "2": ListLoans(prestamoService); break;
                    case "3": ReturnLoan(database, prestamoService); break;
                    case "4": ViewLoanDetail(prestamoService); break;
                    case "5": DeleteLoan(prestamoService, libroService); break;
                    case "0": break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        Consola.Pausa();
                        break;
                }
            } while (opcion != "0");
        }

        private static void CreateLoan(Database database, PrestamoService prestamoService)
        {
            Consola.Titulo("3.1) Crear préstamo");
            string isbn = Consola.LeerTexto("ISBN del Libro: ");
            string doc = Consola.LeerTexto("Documento Usuario: ");
            string codigo = prestamoService.GenerarNuevoId();

            try
            {
                prestamoService.RegistrarPrestamoTransaccional(database, codigo, isbn, doc, DateTime.Now);
                Console.WriteLine($"\nPréstamo {codigo} creado con éxito.");
                Console.WriteLine($"Fecha límite de devolución: {DateTime.Now.AddDays(14):dd/MM/yyyy}");
            }
            catch (LibroNoDisponibleException ex)
            {
                Console.WriteLine($"\nNo disponible: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\nError al crear el préstamo: {ex.Message}");
            }
            Consola.Pausa();
        }

        private static void ListLoans(PrestamoService prestamoService)
        {
            Consola.Titulo("3.2) Listado de préstamos");
            Console.WriteLine("Filtrar: 1) Todos  2) Activos  3) Devueltos  4) Vencidos");
            Console.Write("Opción (Enter = todos): ");
            string? filtro = Console.ReadLine()?.Trim();

            List<Prestamo> lista = filtro switch
            {
                "2" => prestamoService.BuscarPorEstado(EstadoPrestamo.Activo),
                "3" => prestamoService.BuscarPorEstado(EstadoPrestamo.Devuelto),
                "4" => prestamoService.ObtenerTodos().Where(p => p.EstaVencido()).ToList(),
                _ => prestamoService.OrdenarPorFecha()
            };

            Console.WriteLine("\n--- Préstamos ---");
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay préstamos para mostrar.");
            }
            else
            {
                foreach (var p in lista)
                {
                    string vencido = p.EstaVencido() ? " | VENCIDO" : "";
                    Console.WriteLine($"{p.ResumenCorto()}{vencido}");
                }
                Console.WriteLine($"\nTotal: {lista.Count}");
            }
            Consola.Pausa();
        }

        private static void ReturnLoan(Database database, PrestamoService prestamoService)
        {
            Consola.Titulo("3.3) Registrar devolución");
            string id = Consola.LeerTexto("ID del préstamo a devolver (ej. P-001): ");

            bool ok = prestamoService.RegistrarDevolucionTransaccional(database, id);
            Console.WriteLine(ok
                ? $"\nDevolución registrada para el préstamo {id}. El libro vuelve a estar disponible."
                : $"\nNo se pudo registrar la devolución para {id} (no existe o ya fue devuelto).");
            Consola.Pausa();
        }

        private static void ViewLoanDetail(PrestamoService prestamoService)
        {
            Consola.Titulo("3.4) Detalle de préstamo");
            string id = Consola.LeerTexto("ID del préstamo: ");
            var prestamo = prestamoService.ObtenerPorId(id);

            Console.WriteLine();
            Console.WriteLine(prestamo == null ? $"No existe el préstamo {id}." : prestamo.DetalleCompleto());
            Consola.Pausa();
        }

        private static void DeleteLoan(PrestamoService prestamoService, LibroService libroService)
        {
            Consola.Titulo("3.5) Eliminar préstamo");
            string id = Consola.LeerTexto("ID del préstamo a eliminar: ");
            var prestamo = prestamoService.ObtenerPorId(id);

            if (prestamo == null)
            {
                Console.WriteLine($"\nNo existe el préstamo {id}.");
                Consola.Pausa();
                return;
            }

            Console.WriteLine($"\n{prestamo.ResumenCorto()}");
            if (Consola.Confirmar("\n¿Seguro que deseas eliminarlo?"))
            {
                if (prestamo.Estado != EstadoPrestamo.Devuelto)
                {
                    var libro = libroService.BuscarPorIsbn(prestamo.IsbnLibro);
                    if (libro != null)
                    {
                        libro.EstaDisponible = true;
                        libroService.ActualizarLibro(libro.Isbn, libro.TituloLibro, libro.Autor, libro.Categoria, libro.AnioPublicacion);
                    }
                }
                prestamoService.EliminarPrestamoPorId(prestamo.IdPrestamo);
                Console.WriteLine($"\nPréstamo {id} eliminado. Total restante: {prestamoService.ObtenerTotalPrestamos()}");
            }
            else
            {
                Console.WriteLine("\nOperación cancelada.");
            }
            Consola.Pausa();
        }
    }
}