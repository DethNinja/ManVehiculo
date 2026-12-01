using Microsoft.AspNetCore.Mvc;
using Vehiculo3capasBM.Models;
using Vehiculo3capasBM.Negocio;

namespace Vehiculo3capasBM.Controllers;

public class MantenimientoController : Controller
{
    private readonly MantenimientoServicio _servicio;

    public MantenimientoController(MantenimientoServicio servicio) => _servicio = servicio;

    [HttpGet]
    public IActionResult Index(int? idEditar)
    {
        CargarDatosVista();
        if (idEditar.HasValue)
        {
            var mantenimiento = _servicio.Buscar(idEditar.Value);
            if (mantenimiento is null)
                return NotFound();
            return View(mantenimiento);
        }

        return View(new Mantenimiento
        {
            Fecha = DateTime.Today,
            Hora = DateTime.Now.TimeOfDay,
            Estado = "Pendiente"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Guardar(Mantenimiento mantenimiento)
    {
        var esNuevo = mantenimiento.Id == 0;
        if (ModelState.IsValid)
        {
            var error = _servicio.Guardar(mantenimiento);
            if (error is null)
            {
                TempData["Mensaje"] = esNuevo
                    ? "Mantenimiento registrado correctamente."
                    : "Mantenimiento actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, error);
        }

        CargarDatosVista();
        return View("Index", mantenimiento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        TempData["Mensaje"] = _servicio.Eliminar(id)
            ? "Mantenimiento eliminado correctamente."
            : "No se encontró el mantenimiento que intentas eliminar.";
        return RedirectToAction(nameof(Index));
    }

    private void CargarDatosVista()
    {
        ViewBag.Lista = _servicio.Listar();
        ViewBag.Vehiculos = _servicio.ListarVehiculos();
        ViewBag.Tipos = _servicio.ListarTipos();
    }
}
