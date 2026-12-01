using System;
using System.Collections.Generic;
using BibliotecaElCarlitos.Data;
using BibliotecaElCarlitos.models;
using Microsoft.Data.Sqlite;

namespace BibliotecaElCarlitos.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly Database _database;

        public UsuarioRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO usuarios (documento, nombre, contacto, activo)
                VALUES ($documento, $nombre, $contacto, $activo)
                RETURNING id;
                """;

            command.Parameters.AddWithValue("$documento", usuario.Documento);
            command.Parameters.AddWithValue("$nombre", usuario.Nombre);
            command.Parameters.AddWithValue("$contacto", usuario.Contacto);
            command.Parameters.AddWithValue("$activo", usuario.EstaActivo ? 1 : 0);

            var result = command.ExecuteScalar();
            return result is long id ? id : Convert.ToInt64(result);
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT id, documento, nombre, contacto, activo
                FROM usuarios
                ORDER BY id ASC;
                """;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearUsuario(reader));
            }
            return lista;
        }

        public Usuario? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT id, documento, nombre, contacto, activo
                FROM usuarios
                WHERE id = $id;
                """;
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        public Usuario? ObtenerPorDocumento(string documento)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT id, documento, nombre, contacto, activo
                FROM usuarios
                WHERE documento = $documento;
                """;
            command.Parameters.AddWithValue("$documento", documento);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        public bool Actualizar(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                UPDATE usuarios
                SET nombre = $nombre,
                    contacto = $contacto,
                    activo = $activo
                WHERE documento = $documento;
                """;

            command.Parameters.AddWithValue("$nombre", usuario.Nombre);
            command.Parameters.AddWithValue("$contacto", usuario.Contacto);
            command.Parameters.AddWithValue("$activo", usuario.EstaActivo ? 1 : 0);
            command.Parameters.AddWithValue("$documento", usuario.Documento);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "DELETE FROM usuarios WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool EliminarPorDocumento(string documento)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "DELETE FROM usuarios WHERE documento = $documento;";
            command.Parameters.AddWithValue("$documento", documento);

            return command.ExecuteNonQuery() > 0;
        }

        public int ContarTotal()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarActivos()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE activo = 1;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Usuario MapearUsuario(SqliteDataReader reader)
        {
            return new Usuario
            {
                Documento = reader.GetString(reader.GetOrdinal("documento")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Contacto = reader.GetString(reader.GetOrdinal("contacto")),
                EstaActivo = reader.GetInt32(reader.GetOrdinal("activo")) == 1
            };
        }
    }
}