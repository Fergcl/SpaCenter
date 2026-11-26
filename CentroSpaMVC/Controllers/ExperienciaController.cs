using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CentroSpaMVC.Controllers
{
    public class ExperienciaController : Controller
    {
        private readonly ExperienciaRepository _experienciaRepository;

        public ExperienciaController(ExperienciaRepository experienciaRepository)
        {
            _experienciaRepository = experienciaRepository!;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
