using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaElCarlitos.models;
using BibliotecaElCarlitos.Repositories;

namespace BibliotecaElCarlitos.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _repositorio;

        public LibroService(ILibroRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public void AgregarLibro(Libro libro) => _repositorio.Crear(libro);

        public List<Libro> ObtenerTodos() => _repositorio.ObtenerTodos().ToList();

        public List<Libro> BuscarLibros(string criterio)
        {
            return _repositorio.ObtenerTodos()
                .Where(l =>
                    l.Isbn.Equals(criterio, StringComparison.OrdinalIgnoreCase) ||
                    l.TituloLibro.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    l.Autor.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Libro? BuscarPorIsbn(string isbn) => _repositorio.ObtenerPorIsbn(isbn);

        public List<Libro> OrdenarPorTitulo() =>
            _repositorio.ObtenerTodos().OrderBy(l => l.TituloLibro).ToList();

        public List<Libro> OrdenarPorAnio() =>
            _repositorio.ObtenerTodos().OrderBy(l => l.AnioPublicacion).ToList();

        public int ObtenerTotalLibros() => _repositorio.ContarTotal();

        public int ObtenerLibrosDisponibles() => _repositorio.ContarDisponibles();

        public int ObtenerLibrosPrestados() =>
            _repositorio.ObtenerTodos().Count(l => !l.EstaDisponible);

        public bool ActualizarLibro(string isbn, string titulo, string autor, string categoria, ushort anio)
        {
            var libro = _repositorio.ObtenerPorIsbn(isbn);
            if (libro == null) return false;
            libro.TituloLibro = titulo;
            libro.Autor = autor;
            libro.Categoria = categoria;
            libro.AnioPublicacion = anio;
            return _repositorio.Actualizar(libro);
        }

        public bool EliminarLibroPorIsbn(string isbn) => _repositorio.EliminarPorIsbn(isbn);

        public void ReemplazarTodos(IEnumerable<Libro> nuevos)
        {
            foreach (var libro in nuevos)
            {
                if (_repositorio.ObtenerPorIsbn(libro.Isbn) == null)
                {
                    _repositorio.Crear(libro);
                }
            }
        }
    }
}