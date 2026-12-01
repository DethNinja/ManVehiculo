using Microsoft.AspNetCore.Mvc;
using Vehiculo3capasBM.Models;
using Vehiculo3capasBM.Negocio;

namespace Vehiculo3capasBM.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly VehiculoServicio _servicio;

        public VehiculoController (VehiculoServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public IActionResult Index(int? idEditar)
        {
            ViewBag.Lista = _servicio.Listar();
            if(idEditar.HasValue)
            {
                var encontrado = _servicio.Buscar(idEditar.Value);
                if (encontrado is null) return NotFound();
                return View(encontrado);
            }

            return View(new Vehiculo { Yr = DateTime.Now.Year});

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Guardar(Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                string? error = _servicio.Guardar(vehiculo);

                if (error is null)
                {
                    TempData["Mensaje"] = "Vehiculo guardado con exito";
                    return RedirectToAction(nameof(Index));

                }

                ModelState.AddModelError(string.Empty, error);
            }
            ViewBag.Lista = _servicio.Listar();
            return View("Index", vehiculo);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            bool eliminado = _servicio.Eliminar(id);
            TempData["Mensaje"] = eliminado ? "Vehiculo eliminaod con exito" : "no se encontro el vehiculo";
            return RedirectToAction(nameof(Index));
        }
    }
}
