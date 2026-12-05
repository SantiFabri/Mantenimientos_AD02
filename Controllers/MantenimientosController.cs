
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mantenimientos_AD02.Models;
using Mantenimientos_AD02.Services;

namespace Mantenimientos_AD02.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly MantenimientoService _mantenimientoService;
        private readonly VehiculoService _vehiculoService;
        private readonly TipoMantenimientoService _tipoService;

        public MantenimientosController(
            MantenimientoService mantenimientoService,
            VehiculoService vehiculoService,
            TipoMantenimientoService tipoService)
        {
            _mantenimientoService = mantenimientoService;
            _vehiculoService = vehiculoService;
            _tipoService = tipoService;
        }

        // LISTAR MANTENIMIENTOS
        public IActionResult Index()
        {
            var mantenimientos = _mantenimientoService.Listar();
            return View(mantenimientos);
        }

        // CARGAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Crear()
        {
            CargarComboboxes();
            return View();
        }

        // GUARDAR NUEVO MANTENIMIENTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Mantenimiento mantenimiento)
        {
            if (!ModelState.IsValid)
            {
                CargarComboboxes();
                return View(mantenimiento);
            }

            try
            {
                _mantenimientoService.Crear(mantenimiento);
                TempData["Mensaje"] = "Mantenimiento registrado correctamente.";
                TempData["TipoMensaje"] = "success";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                CargarComboboxes();
                return View(mantenimiento);
            }
        }

        // CARGAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var mantenimiento = _mantenimientoService.ObtenerPorId(id);

            if (mantenimiento == null)
            {
                return NotFound();
            }

            CargarComboboxes();
            return View(mantenimiento);
        }

        // ACTUALIZAR MANTENIMIENTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Mantenimiento mantenimiento)
        {
            if (!ModelState.IsValid)
            {
                CargarComboboxes();
                return View(mantenimiento);
            }

            try
            {
                _mantenimientoService.Actualizar(mantenimiento);
                TempData["Mensaje"] = "Mantenimiento actualizado correctamente.";
                TempData["TipoMensaje"] = "success";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                CargarComboboxes();
                return View(mantenimiento);
            }
        }

        // CAMBIAR ESTADO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            try
            {
                _mantenimientoService.CambiarEstado(id, estado);
                TempData["Mensaje"] = "Estado actualizado correctamente.";
                TempData["TipoMensaje"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = ex.Message;
                TempData["TipoMensaje"] = "danger";
            }

            return RedirectToAction(nameof(Index));
        }

        // MOSTRAR CONFIRMACIÓN DE ELIMINACIÓN
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var mantenimiento = _mantenimientoService.ObtenerPorId(id);

            if (mantenimiento == null)
            {
                return NotFound();
            }

            return View(mantenimiento);
        }

        // ELIMINAR MANTENIMIENTO
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmarEliminar(int id)
        {
            try
            {
                _mantenimientoService.Eliminar(id);
                TempData["Mensaje"] = "Mantenimiento eliminado correctamente.";
                TempData["TipoMensaje"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = ex.Message;
                TempData["TipoMensaje"] = "danger";
            }

            return RedirectToAction(nameof(Index));
        }

        // CARGAR DATOS DE LOS COMBOBOX DESDE SQL SERVER
        private void CargarComboboxes()
        {
            ViewBag.Vehiculos = new SelectList(
                _vehiculoService.Listar(),
                "Id",
                "Placa"
            );

            ViewBag.TiposMantenimiento = new SelectList(
                _tipoService.Listar(),
                "Id",
                "Nombre"
            );

            ViewBag.Estados = new SelectList(
                new List<string>
                {
                    "PENDIENTE",
                    "EN PROCESO",
                    "FINALIZADO",
                    "CANCELADO"
                }
            );
        }
    }
}
