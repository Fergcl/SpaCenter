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

        //Detalle de una experiencia
        [HttpGet]
        public IActionResult Details(int id)
        {
            Reserva? reserva = _reservaRepository.GetReservaById(id);
            if (reserva is null)
            {
                return NotFound();
            }

            return View(reserva);
        }
    }
}
