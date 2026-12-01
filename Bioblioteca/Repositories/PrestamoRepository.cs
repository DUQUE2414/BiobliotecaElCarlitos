using System;
using System.Collections.Generic;
using System.Globalization;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
using Microsoft.Data.Sqlite;

namespace BibliotecaElCarlitos.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly Database _database;

        public PrestamoRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO prestamos (codigo, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES (
                    $codigo,
                    (SELECT id FROM libros WHERE lower(isbn) = lower($isbn)),
                    (SELECT id FROM usuarios WHERE documento = $documento),
                    $fechaPrestamo,
                    $fechaLimite,
                    $fechaDevolucion,
                    $estado
                )
                RETURNING id;
                """;

            command.Parameters.AddWithValue("$codigo", prestamo.IdPrestamo);
            command.Parameters.AddWithValue("$isbn", prestamo.IsbnLibro);
            command.Parameters.AddWithValue("$documento", prestamo.DocumentoUsuario);
            command.Parameters.AddWithValue("$fechaPrestamo", prestamo.FechaPrestamo.ToString("O", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$fechaLimite", prestamo.FechaPrestamo.AddDays(14).ToString("O", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$fechaDevolucion",
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("O", CultureInfo.InvariantCulture)
                    : DBNull.Value);
            command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

            var result = command.ExecuteScalar();
            return result is long id ? id : Convert.ToInt64(result);
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            var lista = new List<Prestamo>();
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT p.codigo, l.isbn, u.documento, u.nombre, p.fecha_prestamo, p.fecha_devolucion, p.estado
                FROM prestamos p
                INNER JOIN libros l ON l.id = p.libro_id
                INNER JOIN usuarios u ON u.id = p.usuario_id
                ORDER BY p.id ASC;
                """;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearPrestamo(reader));
            }
            return lista;
        }

        public Prestamo? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT p.codigo, l.isbn, u.documento, u.nombre, p.fecha_prestamo, p.fecha_devolucion, p.estado
                FROM prestamos p
                INNER JOIN libros l ON l.id = p.libro_id
                INNER JOIN usuarios u ON u.id = p.usuario_id
                WHERE p.id = $id;
                """;
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearPrestamo(reader) : null;
        }

        public Prestamo? ObtenerPorCodigo(string codigo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT p.codigo, l.isbn, u.documento, u.nombre, p.fecha_prestamo, p.fecha_devolucion, p.estado
                FROM prestamos p
                INNER JOIN libros l ON l.id = p.libro_id
                INNER JOIN usuarios u ON u.id = p.usuario_id
                WHERE lower(p.codigo) = lower($codigo);
                """;
            command.Parameters.AddWithValue("$codigo", codigo);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearPrestamo(reader) : null;
        }

        public bool Actualizar(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                UPDATE prestamos
                SET fecha_devolucion = $fechaDevolucion,
                    estado = $estado
                WHERE lower(codigo) = lower($codigo);
                """;

            command.Parameters.AddWithValue("$fechaDevolucion",
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("O", CultureInfo.InvariantCulture)
                    : DBNull.Value);
            command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
            command.Parameters.AddWithValue("$codigo", prestamo.IdPrestamo);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "DELETE FROM prestamos WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool EliminarPorCodigo(string codigo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "DELETE FROM prestamos WHERE lower(codigo) = lower($codigo);";
            command.Parameters.AddWithValue("$codigo", codigo);

            return command.ExecuteNonQuery() > 0;
        }

        public int ContarActivos()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo';";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Prestamo MapearPrestamo(SqliteDataReader reader)
        {
            int ordFechaDev = reader.GetOrdinal("fecha_devolucion");
            DateTime? fechaDev = reader.IsDBNull(ordFechaDev)
                ? null
                : DateTime.Parse(reader.GetString(ordFechaDev), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

            DateTime fechaPrest = DateTime.Parse(
                reader.GetString(reader.GetOrdinal("fecha_prestamo")),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind
            );

            Enum.TryParse<EstadoPrestamo>(reader.GetString(reader.GetOrdinal("estado")), out var estado);

            return new Prestamo
            {
                IdPrestamo = reader.GetString(reader.GetOrdinal("codigo")),
                IsbnLibro = reader.GetString(reader.GetOrdinal("isbn")),
                DocumentoUsuario = reader.GetString(reader.GetOrdinal("documento")),
                NombreUsuario = reader.GetString(reader.GetOrdinal("nombre")),
                FechaPrestamo = fechaPrest,
                FechaDevolucion = fechaDev,
                Estado = estado
            };
        }
    }
}