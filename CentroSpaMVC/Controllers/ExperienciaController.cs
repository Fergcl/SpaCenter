using CentroSpaMVC.Models;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CentroSpaMVC.Controllers
{
    public class ExperienciaController : Controller
    {
        private readonly ExperienciaRepository _experienciaRepository;

        public ExperienciaController(ExperienciaRepository experienciaRepository)
        {
            _experienciaRepository = experienciaRepository;
        }

        //Listado de reservas. Index por defecto. Desde aquí, se realizan las demás acciones con botones.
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

            try
            {
                _experienciaRepository.Update(experiencia);
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                ModelState.AddModelError(nameof(Cliente.Email), "Ya existe otro cliente con ese email.");
                return View(experiencia);
            }

            return RedirectToAction(nameof(Index));
        }

        //Eliminar una experiencia
        [HttpGet]
        public IActionResult Delete(int id)
        {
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

            return RedirectToAction(nameof(Index));
        }
    }
}
