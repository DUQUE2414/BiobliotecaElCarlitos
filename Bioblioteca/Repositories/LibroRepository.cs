using System;
using System.Collections.Generic;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
using Microsoft.Data.Sqlite;

namespace BibliotecaElCarlitos.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly Database _database;

        public LibroRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Libro libro)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO libros (isbn, titulo, autor, categoria, anio, disponible)
                VALUES ($isbn, $titulo, $autor, $categoria, $anio, $disponible)
                RETURNING id;
                """;

            command.Parameters.AddWithValue("$isbn", libro.Isbn);
            command.Parameters.AddWithValue("$titulo", libro.TituloLibro);
            command.Parameters.AddWithValue("$autor", libro.Autor);
            command.Parameters.AddWithValue("$categoria", libro.Categoria);
            command.Parameters.AddWithValue("$anio", (int)libro.AnioPublicacion);
            command.Parameters.AddWithValue("$disponible", libro.EstaDisponible ? 1 : 0);

            var result = command.ExecuteScalar();
            return result is long id ? id : Convert.ToInt64(result);
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            var lista = new List<Libro>();
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT id, isbn, titulo, autor, categoria, anio, disponible
                FROM libros
                ORDER BY id ASC;
                """;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearLibro(reader));
            }
            return lista;
        }

        public Libro? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT id, isbn, titulo, autor, categoria, anio, disponible
                FROM libros
                WHERE id = $id;
                """;
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearLibro(reader) : null;
        }

        public Libro? ObtenerPorIsbn(string isbn)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT id, isbn, titulo, autor, categoria, anio, disponible
                FROM libros
                WHERE lower(isbn) = lower($isbn);
                """;
            command.Parameters.AddWithValue("$isbn", isbn);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearLibro(reader) : null;
        }

        public bool Actualizar(Libro libro)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                UPDATE libros
                SET titulo = $titulo,
                    autor = $autor,
                    categoria = $categoria,
                    anio = $anio,
                    disponible = $disponible
                WHERE lower(isbn) = lower($isbn);
                """;

            command.Parameters.AddWithValue("$titulo", libro.TituloLibro);
            command.Parameters.AddWithValue("$autor", libro.Autor);
            command.Parameters.AddWithValue("$categoria", libro.Categoria);
            command.Parameters.AddWithValue("$anio", (int)libro.AnioPublicacion);
            command.Parameters.AddWithValue("$disponible", libro.EstaDisponible ? 1 : 0);
            command.Parameters.AddWithValue("$isbn", libro.Isbn);

            return command.ExecuteNonQuery() > 0;
        }

        public bool ActualizarDisponibilidad(string isbn, bool disponible)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                UPDATE libros
                SET disponible = $disponible
                WHERE lower(isbn) = lower($isbn);
                """;
            command.Parameters.AddWithValue("$disponible", disponible ? 1 : 0);
            command.Parameters.AddWithValue("$isbn", isbn);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "DELETE FROM libros WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool EliminarPorIsbn(string isbn)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "DELETE FROM libros WHERE lower(isbn) = lower($isbn);";
            command.Parameters.AddWithValue("$isbn", isbn);

            return command.ExecuteNonQuery() > 0;
        }

        public int ContarTotal()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM libros;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarDisponibles()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM libros WHERE disponible = 1;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Libro MapearLibro(SqliteDataReader reader)
        {
            return new Libro
            {
                Isbn = reader.GetString(reader.GetOrdinal("isbn")),
                TituloLibro = reader.GetString(reader.GetOrdinal("titulo")),
                Autor = reader.GetString(reader.GetOrdinal("autor")),
                Categoria = reader.GetString(reader.GetOrdinal("categoria")),
                AnioPublicacion = (ushort)reader.GetInt32(reader.GetOrdinal("anio")),
                EstaDisponible = reader.GetInt32(reader.GetOrdinal("disponible")) == 1
            };
        }
    }
}