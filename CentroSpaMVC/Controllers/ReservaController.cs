using CentroSpaMVC.Filters;
using CentroSpaMVC.Models;
using CentroSpaMVC.Models.ViewModels;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CentroSpaMVC.Controllers
{
    [RequiereLogin]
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

            vm.Estados = new[] { "Pendiente", "Confirmada", "Cancelada", "Completada" }
                .Select(e => new SelectListItem(e, e));
        }

        private void ValidarAforo(Reserva reserva)
        {
            Experiencia? experiencia = _experienciaRepository.GetExperienciaById(reserva.ExperienciaId);

            if (experiencia is null)
                return;   //el [Range] de ExperienciaId ya avisa si no se ha elegido

            //Una reserva cancelada no ocupa plazas
            if (reserva.Estado == "Cancelada")
                return;

            //Plazas ya ocupadas a esa hora, sin contar esta reserva (en Create, Id = 0)
            int ocupadas = _reservaRepository.GetPlazasOcupadas(reserva.ExperienciaId, reserva.Fecha, reserva.Hora, reserva.Id);

            int libres = experiencia.NumeroMaximoPersonas - ocupadas;

            if (reserva.NumeroPersonas > libres)
            {
                ModelState.AddModelError("Reserva.NumeroPersonas",
                    libres > 0
                        ? $"Solo quedan {libres} plazas libres a esa hora (aforo: {experiencia.NumeroMaximoPersonas})."
                        : "No quedan plazas libres a esa hora.");
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Reserva> listaReservas = _reservaRepository.GetReservas();
            return View(listaReservas);
        }

        //Detalle de una reserva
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
            vm.Reserva.Fecha = DateOnly.FromDateTime(DateTime.Today);
            CargarListas(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReservaFormViewModel vm)
        {
            //No superar el máximo de personas de la experiencia
            ValidarAforo(vm.Reserva);

            if (!ModelState.IsValid)
            {
                CargarListas(vm);
                return View(vm);
            }

            _reservaRepository.Insert(vm.Reserva);
            TempData["Mensaje"] = "Reserva creada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Cancelar(int id)
        {
            Reserva? reserva = _reservaRepository.GetReservaById(id);

            if (reserva is null)
            {
                return NotFound();
            }

            if (reserva.Estado == "Cancelada")
            {
                TempData["Error"] = "Esta reserva ya estaba cancelada.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(reserva);
        }

        [HttpPost, ActionName("Cancelar")]
        [ValidateAntiForgeryToken]
        public IActionResult CancelarConfirmado(int id)
        {
            _reservaRepository.Cancelar(id);
            TempData["Mensaje"] = "Reserva cancelada.";
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Disponibilidad(int? experienciaId, DateOnly? fecha, TimeOnly? hora)
        {
            DisponibilidadViewModel vm = new()
            {
                ExperienciaId = experienciaId,
                Fecha = fecha ?? DateOnly.FromDateTime(DateTime.Today),
                Hora = hora ?? new TimeOnly(10, 0),
                Experiencias = _experienciaRepository.GetExperiencias()
                    .Select(e => new SelectListItem(e.Nombre, e.Id.ToString()))
            };

            if (experienciaId.HasValue && fecha.HasValue && hora.HasValue)
            {
                vm.ExperienciaElegida = _experienciaRepository.GetExperienciaById(experienciaId.Value);

                if (vm.ExperienciaElegida is not null)
                {
                    vm.PlazasOcupadas = _reservaRepository.GetPlazasOcupadas(experienciaId.Value, fecha.Value, hora.Value);
                }
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Reserva? reserva = _reservaRepository.GetReservaById(id);

            if (reserva is null)
            {
                return NotFound();
            }

            ReservaFormViewModel vm = new() { Reserva = reserva };
            CargarListas(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ReservaFormViewModel vm)
        {
            ValidarAforo(vm.Reserva);

            if (!ModelState.IsValid)
            {
                CargarListas(vm);
                return View(vm);
            }

            _reservaRepository.Update(vm.Reserva);
            TempData["Mensaje"] = "Reserva actualizada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult BuscarPorCliente(int? clienteId)
        {
            ReservaBusquedaViewModel vm = new()
            {
                ClienteId = clienteId,
                Clientes = _clienteRepository.GetClientes()
                    .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()))
            };

            if (clienteId.HasValue)
            {
                vm.Reservas = _reservaRepository.GetReservasPorCliente(clienteId.Value);
            }

            return View(vm);
        }

    }
}
