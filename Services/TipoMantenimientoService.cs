
using Mantenimientos_AD02.Models;
using Mantenimientos_AD02.Repositories;

namespace Mantenimientos_AD02.Services
{
    public class TipoMantenimientoService
    {
        private readonly TipoMantenimientoRepository _repository;

        public TipoMantenimientoService(TipoMantenimientoRepository repository)
        {
            _repository = repository;
        }

        public List<TipoMantenimiento> Listar()
        {
            return _repository.Listar();
        }

        public TipoMantenimiento? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }
    }
}
