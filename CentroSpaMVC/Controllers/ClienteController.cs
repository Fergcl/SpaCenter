using CentroSpaMVC.Models;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CentroSpaMVC.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ClienteRepository _clienteRepository;

        public ClienteController(ClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository!;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Cliente> listaClientes = _clienteRepository.GetClientes();

            return View(listaClientes);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Cliente? clientePorId = _clienteRepository.GetClienteById(id);
            if (clientePorId is null)
            {
                return NotFound();
            }

            return View(clientePorId);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create (Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente); //si no es valido, vuelve al formulario con los datos que tenía
            }

            _clienteRepository.Insert(cliente);

            return RedirectToAction(nameof(Index)); //así avisa si se cambia el nombre del método
        }
    }
}
