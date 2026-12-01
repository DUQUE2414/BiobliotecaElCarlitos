using System.Collections.Generic;
using BibliotecaElCarlitos.models;

namespace BibliotecaElCarlitos.Repositories
{
    public interface ILibroRepository
    {
        long Crear(Libro libro);
        IReadOnlyList<Libro> ObtenerTodos();
        Libro? ObtenerPorId(long id);
        Libro? ObtenerPorIsbn(string isbn);
        bool Actualizar(Libro libro);
        bool ActualizarDisponibilidad(string isbn, bool disponible);
        bool Eliminar(long id);
        bool EliminarPorIsbn(string isbn);
        int ContarTotal();
        int ContarDisponibles();
    }
}