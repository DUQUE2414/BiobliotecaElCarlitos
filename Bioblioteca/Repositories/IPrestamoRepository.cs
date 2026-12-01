using System.Collections.Generic;
using BibliotecaElCarlitos.models;

namespace BibliotecaElCarlitos.Repositories
{
    public interface IPrestamoRepository
    {
        long Crear(Prestamo prestamo);
        IReadOnlyList<Prestamo> ObtenerTodos();
        Prestamo? ObtenerPorId(long id);
        Prestamo? ObtenerPorCodigo(string codigo);
        bool Actualizar(Prestamo prestamo);
        bool Eliminar(long id);
        bool EliminarPorCodigo(string codigo);
        int ContarActivos();
    }
}