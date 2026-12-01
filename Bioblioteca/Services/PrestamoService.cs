using System;
using System.Globalization;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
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

    public partial class PrestamoService
    {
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
                throw new InvalidOperationException("Violación de restricción en base de datos (posible código o registro duplicado).", ex);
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