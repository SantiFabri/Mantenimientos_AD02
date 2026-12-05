
using Mantenimientos_AD02.Models;
using Mantenimientos_AD02.Repositories;

namespace Mantenimientos_AD02.Services
{
    public class VehiculoService
    {
        private readonly VehiculoRepository _repository;

        public VehiculoService(VehiculoRepository repository)
        {
            _repository = repository;
        }

        public List<Vehiculo> Listar()
        {
            return _repository.Listar();
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }
    }
}
