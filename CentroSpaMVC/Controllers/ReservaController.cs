using CentroSpaMVC.Models;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CentroSpaMVC.Controllers
{
    public class ReservaController : Controller
    {
        private readonly ReservaRepository _reservaRepository;

        public ReservaController(ReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository!;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Reserva> listaReservas = _reservaRepository.GetReservas();
            return View(listaReservas);
        }
    }
}
