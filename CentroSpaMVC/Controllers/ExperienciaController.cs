using CentroSpaMVC.Models;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CentroSpaMVC.Filters;


namespace CentroSpaMVC.Controllers
{
    [RequiereLogin]
    public class ExperienciaController : Controller
    {
        private readonly ExperienciaRepository _experienciaRepository;
        private readonly ReservaRepository _reservaRepository;

        public ExperienciaController(ExperienciaRepository experienciaRepository,
                              ReservaRepository reservaRepository)
        {
            _experienciaRepository = experienciaRepository;
            _reservaRepository = reservaRepository;
        }

        private bool EsAdmin() => HttpContext.Session.GetString(ClavesSesion.Rol) == "Admin";

        //Listado de experiencias. Index por defecto. Desde aquí, se realizan las demás acciones con botones.
        [HttpGet]
        public IActionResult Index()
        {
            List<Experiencia> listaExperiencias = _experienciaRepository.GetExperiencias();

            return View(listaExperiencias);
        }

        //Detalle de una experiencia
        [HttpGet]
        public IActionResult Details(int id)
        {
            Experiencia? experiencia = _experienciaRepository.GetExperienciaById(id);
            if (experiencia is null)
            {
                return NotFound();
            }

            experiencia.Reservas = _reservaRepository.GetReservasPorExperiencia(id);

            return View(experiencia);
        }

        //Crear una experiencia
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Experiencia experiencia)
        {
            if (!ModelState.IsValid)
            {
                return View(experiencia); //si no es valido, vuelve al formulario con los datos que tenía
            }

            _experienciaRepository.Insert(experiencia);

            TempData["Mensaje"] = $"Experiencia «{experiencia.Nombre}» creada.";
            return RedirectToAction(nameof(Index)); //así avisa si se cambia el nombre del método
        }

        //Editar una experiencia
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Experiencia? experiencia = _experienciaRepository.GetExperienciaById(id);

            if (experiencia is null)
            {
                return NotFound();
            }

            return View(experiencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Experiencia experiencia)
        {
            if (!ModelState.IsValid)
            {
                return View(experiencia);
            }
            _experienciaRepository.Update(experiencia);

            TempData["Mensaje"] = $"Experiencia «{experiencia.Nombre}» actualizada.";
            return RedirectToAction(nameof(Index));
        }

        //Eliminar una experiencia
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!EsAdmin())
            {
                TempData["Error"] = "Solo un administrador puede eliminar clientes.";
                return RedirectToAction(nameof(Index));
            }
            Experiencia? experiencia = _experienciaRepository.GetExperienciaById(id);

            if (experiencia is null)
            {
                return NotFound();
            }

            return View(experiencia);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!EsAdmin())
            {
                TempData["Error"] = "Solo un administrador puede eliminar clientes.";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _experienciaRepository.Delete(id);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                Experiencia? experiencia = _experienciaRepository.GetExperienciaById(id);
                ModelState.AddModelError("", "No se puede eliminar: la experiencia tiene reservas asociadas.");
                return View("Delete", experiencia);
            }

            TempData["Mensaje"] = "Experiencia eliminada.";
            return RedirectToAction(nameof(Index));
        }
    }
}
