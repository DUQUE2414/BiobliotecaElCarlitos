using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaElCarlitos.models;
using BibliotecaElCarlitos.Repositories;

namespace BibliotecaElCarlitos.Services
{
    public partial class PrestamoService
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

        public void ReemplazarTodos(IEnumerable<Prestamo> nuevos)
        {
            foreach (var prestamo in nuevos)
            {
                if (_repositorio.ObtenerPorCodigo(prestamo.IdPrestamo) == null)
                {
                    _repositorio.Crear(prestamo);
                }
            }
        }
    }
}