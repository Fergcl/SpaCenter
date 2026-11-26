using CentroSpaMVC.Models;
using CentroSpaMVC.Models.ViewModels;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CentroSpaMVC.Controllers
{
    public class ReservaController : Controller
    {
        private readonly ReservaRepository _reservaRepository;
        private readonly ExperienciaRepository _experienciaRepository;
        private readonly ClienteRepository _clienteRepository;

        public ReservaController(ReservaRepository reservaRepository, ExperienciaRepository experienciaRepository, ClienteRepository clienteRepository)
        {
            _reservaRepository = reservaRepository;
            _experienciaRepository = experienciaRepository;
            _clienteRepository = clienteRepository;
        }

        private void CargarListas(ReservaFormViewModel vm)
        {
            vm.Clientes = _clienteRepository.GetClientes()
                .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()));

            vm.Experiencias = _experienciaRepository.GetExperiencias()
                .Select(e => new SelectListItem(e.Nombre, e.Id.ToString()));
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

        [HttpGet]
        public IActionResult Create()
        {
            ReservaFormViewModel vm = new();
            CargarListas(vm);
            return View(vm);
        }
    }
}
