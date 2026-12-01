using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
using BibliotecaElCarlitos.Repositories;
using Microsoft.Data.Sqlite;

namespace BibliotecaElCarlitos.Services
{
    public class LibroNoDisponibleException : Exception
    {
        public string Isbn { get; }
        public LibroNoDisponibleException(string isbn, string mensaje) : base(mensaje)
        {
            Isbn = isbn;
        }
    }

    public class PrestamoService
    {
        private readonly IPrestamoRepository _repositorio;

        public PrestamoService(IPrestamoRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Prestamo> ObtenerTodos() => _repositorio.ObtenerTodos().ToList();

        public Prestamo? ObtenerPorId(string codigo) => _repositorio.ObtenerPorCodigo(codigo);

        public List<Prestamo> BuscarPorId(string codigo) =>
            _repositorio.ObtenerTodos()
                .Where(p => p.IdPrestamo.Equals(codigo, StringComparison.OrdinalIgnoreCase))
                .ToList();

        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado) =>
            _repositorio.ObtenerTodos().Where(p => p.Estado == estado).ToList();

        public List<Prestamo> OrdenarPorFecha() =>
            _repositorio.ObtenerTodos().OrderBy(p => p.FechaPrestamo).ToList();

        public int ObtenerTotalPrestamos() => _repositorio.ObtenerTodos().Count;

        public int ObtenerPrestamosActivos() => _repositorio.ContarActivos();

        public int ObtenerPrestamosDevueltos() =>
            _repositorio.ObtenerTodos().Count(p => p.Estado == EstadoPrestamo.Devuelto);

        public int ObtenerPrestamosVencidos() =>
            _repositorio.ObtenerTodos().Count(p => p.EstaVencido());

        public double ObtenerPromedioDiasPrestamo()
        {
            var todos = _repositorio.ObtenerTodos();
            return todos.Count == 0 ? 0 : todos.Average(p => p.DiasTranscurridos());
        }

        public string GenerarNuevoId()
        {
            int max = _repositorio.ObtenerTodos()
                .Select(p => int.TryParse(p.IdPrestamo.Replace("P-", ""), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"P-{max + 1:000}";
        }

        public bool EliminarPrestamoPorId(string codigo) => _repositorio.EliminarPorCodigo(codigo);

        public void RegistrarPrestamoTransaccional(Database database, string codigo, string isbn, string documento, DateTime fechaPrestamo)
        {
            using var connection = database.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                long libroId;
                int disponible;

                using (var cmdLibro = connection.CreateCommand())
                {
                    cmdLibro.Transaction = transaction;
                    cmdLibro.CommandText = "SELECT id, disponible FROM libros WHERE lower(isbn) = lower($isbn);";
                    cmdLibro.Parameters.AddWithValue("$isbn", isbn);

                    using var reader = cmdLibro.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"No existe un libro con ISBN '{isbn}'.");
                    }
                    libroId = reader.GetInt64(0);
                    disponible = reader.GetInt32(1);
                }

                if (disponible == 0)
                {
                    throw new LibroNoDisponibleException(isbn, $"El libro con ISBN '{isbn}' ya se encuentra prestado.");
                }

                long usuarioId;
                int activo;

                using (var cmdUsuario = connection.CreateCommand())
                {
                    cmdUsuario.Transaction = transaction;
                    cmdUsuario.CommandText = "SELECT id, activo FROM usuarios WHERE documento = $documento;";
                    cmdUsuario.Parameters.AddWithValue("$documento", documento);

                    using var reader = cmdUsuario.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"No existe un usuario con documento '{documento}'.");
                    }
                    usuarioId = reader.GetInt64(0);
                    activo = reader.GetInt32(1);
                }

                if (activo == 0)
                {
                    throw new InvalidOperationException($"El usuario con documento '{documento}' está inactivo.");
                }

                using (var cmdInsert = connection.CreateCommand())
                {
                    cmdInsert.Transaction = transaction;
                    cmdInsert.CommandText = """
                        INSERT INTO prestamos (codigo, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                        VALUES ($codigo, $libroId, $usuarioId, $fechaPrestamo, $fechaLimite, NULL, 'Activo');
                        """;
                    cmdInsert.Parameters.AddWithValue("$codigo", codigo);
                    cmdInsert.Parameters.AddWithValue("$libroId", libroId);
                    cmdInsert.Parameters.AddWithValue("$usuarioId", usuarioId);
                    cmdInsert.Parameters.AddWithValue("$fechaPrestamo", fechaPrestamo.ToString("O", CultureInfo.InvariantCulture));
                    cmdInsert.Parameters.AddWithValue("$fechaLimite", fechaPrestamo.AddDays(14).ToString("O", CultureInfo.InvariantCulture));
                    cmdInsert.ExecuteNonQuery();
                }

                using (var cmdUpdateLibro = connection.CreateCommand())
                {
                    cmdUpdateLibro.Transaction = transaction;
                    cmdUpdateLibro.CommandText = "UPDATE libros SET disponible = 0 WHERE id = $libroId;";
                    cmdUpdateLibro.Parameters.AddWithValue("$libroId", libroId);
                    cmdUpdateLibro.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                transaction.Rollback();
                throw new InvalidOperationException("Violación de restricción en base de datos (posible duplicado).", ex);
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool RegistrarDevolucionTransaccional(Database database, string codigoPrestamo)
        {
            using var connection = database.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                long libroId;
                string estadoActual;

                using (var cmdBuscar = connection.CreateCommand())
                {
                    cmdBuscar.Transaction = transaction;
                    cmdBuscar.CommandText = "SELECT libro_id, estado FROM prestamos WHERE lower(codigo) = lower($codigo);";
                    cmdBuscar.Parameters.AddWithValue("$codigo", codigoPrestamo);

                    using var reader = cmdBuscar.ExecuteReader();
                    if (!reader.Read())
                    {
                        transaction.Rollback();
                        return false;
                    }
                    libroId = reader.GetInt64(0);
                    estadoActual = reader.GetString(1);
                }

                if (estadoActual == EstadoPrestamo.Devuelto.ToString())
                {
                    transaction.Rollback();
                    return false;
                }

                using (var cmdPrestamo = connection.CreateCommand())
                {
                    cmdPrestamo.Transaction = transaction;
                    cmdPrestamo.CommandText = """
                        UPDATE prestamos
                        SET estado = 'Devuelto',
                            fecha_devolucion = $fechaDev
                        WHERE lower(codigo) = lower($codigo);
                        """;
                    cmdPrestamo.Parameters.AddWithValue("$fechaDev", DateTime.Now.ToString("O", CultureInfo.InvariantCulture));
                    cmdPrestamo.Parameters.AddWithValue("$codigo", codigoPrestamo);
                    cmdPrestamo.ExecuteNonQuery();
                }

                using (var cmdLibro = connection.CreateCommand())
                {
                    cmdLibro.Transaction = transaction;
                    cmdLibro.CommandText = "UPDATE libros SET disponible = 1 WHERE id = $libroId;";
                    cmdLibro.Parameters.AddWithValue("$libroId", libroId);
                    cmdLibro.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}