
using Mantenimientos_AD02.Models;
using Mantenimientos_AD02.Repositories;

namespace Mantenimientos_AD02.Services
{
    public class MantenimientoService
    {
        private readonly MantenimientoRepository _mantenimientoRepository;
        private readonly VehiculoRepository _vehiculoRepository;
        private readonly TipoMantenimientoRepository _tipoRepository;

        public MantenimientoService(
            MantenimientoRepository mantenimientoRepository,
            VehiculoRepository vehiculoRepository,
            TipoMantenimientoRepository tipoRepository)
        {
            _mantenimientoRepository = mantenimientoRepository;
            _vehiculoRepository = vehiculoRepository;
            _tipoRepository = tipoRepository;
        }

        public List<Mantenimiento> Listar()
        {
            return _mantenimientoRepository.Listar();
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            return _mantenimientoRepository.ObtenerPorId(id);
        }

        public void Crear(Mantenimiento mantenimiento)
        {
            Validar(mantenimiento);
            _mantenimientoRepository.Crear(mantenimiento);
        }

        public void Actualizar(Mantenimiento mantenimiento)
        {
            if (mantenimiento.Id <= 0 ||
                _mantenimientoRepository.ObtenerPorId(mantenimiento.Id) == null)
            {
                throw new ArgumentException("El mantenimiento no existe.");
            }

            Validar(mantenimiento);
            _mantenimientoRepository.Actualizar(mantenimiento);
        }

        public void CambiarEstado(int id, string estado)
        {
            if (_mantenimientoRepository.ObtenerPorId(id) == null)
            {
                throw new ArgumentException("El mantenimiento no existe.");
            }

            if (string.IsNullOrWhiteSpace(estado))
            {
                throw new ArgumentException("Debe seleccionar un estado.");
            }

            if (estado.Length > 30)
            {
                throw new ArgumentException("El estado no puede superar 30 caracteres.");
            }

            _mantenimientoRepository.CambiarEstado(id, estado);
        }

        public void Eliminar(int id)
        {
            if (_mantenimientoRepository.ObtenerPorId(id) == null)
            {
                throw new ArgumentException("El mantenimiento no existe.");
            }

            _mantenimientoRepository.Eliminar(id);
        }

        private void Validar(Mantenimiento mantenimiento)
        {
            if (mantenimiento.IdVehiculo <= 0 ||
                _vehiculoRepository.ObtenerPorId(mantenimiento.IdVehiculo) == null)
            {
                throw new ArgumentException("Seleccione un vehículo válido.");
            }

            if (mantenimiento.IdTipoMantenimiento <= 0 ||
                _tipoRepository.ObtenerPorId(mantenimiento.IdTipoMantenimiento) == null)
            {
                throw new ArgumentException("Seleccione un tipo de mantenimiento válido.");
            }

            if (mantenimiento.Fecha == DateTime.MinValue)
            {
                throw new ArgumentException("La fecha es obligatoria.");
            }

            if (mantenimiento.Hora < TimeSpan.Zero ||
                mantenimiento.Hora >= TimeSpan.FromDays(1))
            {
                throw new ArgumentException("Ingrese una hora válida.");
            }

            if (mantenimiento.Kilometraje < 0)
            {
                throw new ArgumentException("El kilometraje no puede ser negativo.");
            }

            if (string.IsNullOrWhiteSpace(mantenimiento.Estado))
            {
                throw new ArgumentException("El estado es obligatorio.");
            }

            if (mantenimiento.Estado.Length > 30)
            {
                throw new ArgumentException("El estado no puede superar 30 caracteres.");
            }

            if (mantenimiento.Observaciones?.Length > 500)
            {
                throw new ArgumentException("Las observaciones no pueden superar 500 caracteres.");
            }
        }
    }
}
