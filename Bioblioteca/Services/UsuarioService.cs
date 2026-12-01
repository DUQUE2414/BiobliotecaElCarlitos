using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaElCarlitos.models;
using BibliotecaElCarlitos.Repositories;

namespace BibliotecaElCarlitos.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repositorio;

        public UsuarioService(IUsuarioRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public void AgregarUsuario(Usuario usuario) => _repositorio.Crear(usuario);

        public List<Usuario> ObtenerTodos() => _repositorio.ObtenerTodos().ToList();

        public Usuario? BuscarPorDocumento(string documento) =>
            _repositorio.ObtenerPorDocumento(documento);

        public List<Usuario> BuscarUsuarios(string criterio)
        {
            return _repositorio.ObtenerTodos()
                .Where(u =>
                    u.Documento.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    u.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Usuario> OrdenarPorNombre() =>
            _repositorio.ObtenerTodos().OrderBy(u => u.Nombre).ToList();

        public int ObtenerTotalUsuarios() => _repositorio.ContarTotal();

        public int ObtenerUsuariosActivos() => _repositorio.ContarActivos();

        public int ObtenerUsuariosInactivos() =>
            _repositorio.ObtenerTodos().Count(u => !u.EstaActivo);

        public bool ActualizarUsuario(string documento, string nombre, string contacto, bool estaActivo)
        {
            var usuario = _repositorio.ObtenerPorDocumento(documento);
            if (usuario == null) return false;
            usuario.Nombre = nombre;
            usuario.Contacto = contacto;
            usuario.EstaActivo = estaActivo;
            return _repositorio.Actualizar(usuario);
        }

        public bool EliminarPorDocumento(string documento) =>
            _repositorio.EliminarPorDocumento(documento);

        public void ReemplazarTodos(IEnumerable<Usuario> nuevos)
        {
            foreach (var usuario in nuevos)
            {
                if (_repositorio.ObtenerPorDocumento(usuario.Documento) == null)
                {
                    _repositorio.Crear(usuario);
                }
            }
        }
    }
}