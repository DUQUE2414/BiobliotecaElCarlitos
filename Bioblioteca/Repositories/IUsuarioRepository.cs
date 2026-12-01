using System.Collections.Generic;
using BibliotecaElCarlitos.models;

namespace BibliotecaElCarlitos.Repositories
{
    public interface IUsuarioRepository
    {
        long Crear(Usuario usuario);
        IReadOnlyList<Usuario> ObtenerTodos();
        Usuario? ObtenerPorId(long id);
        Usuario? ObtenerPorDocumento(string documento);
        bool Actualizar(Usuario usuario);
        bool Eliminar(long id);
        bool EliminarPorDocumento(string documento);
        int ContarTotal();
        int ContarActivos();
    }
}