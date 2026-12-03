using CentroSpaMVC.Models;
using CentroSpaMVC.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CentroSpaMVC.Filters;

namespace CentroSpaMVC.Controllers
{
    [RequiereLogin]
    public class ClienteController : Controller
    {
        private readonly ClienteRepository _clienteRepository;

        public ClienteController(ClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        private bool EsAdmin() => HttpContext.Session.GetString(ClavesSesion.Rol) == "Admin";

        //Listado de clientes. Index por defecto. Desde aquí, se realizan las demás acciones con botones.
        [HttpGet]
        public IActionResult Index()
        {
            List<Cliente> listaClientes = _clienteRepository.GetClientes();

            return View(listaClientes);
        }

        //Detalle de un cliente
        [HttpGet]
        public IActionResult Details(int id)
        {
            Cliente? cliente = _clienteRepository.GetClienteById(id);
            if (cliente is null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        //Crear un cliente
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

            //Caprutrar el error de que el email es unique
            try
            {
                _clienteRepository.Insert(cliente);
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                ModelState.AddModelError(nameof(Cliente.Email), "Ya existe un cliente con ese email.");
                return View(cliente);
            }

            TempData["Mensaje"] = $"Cliente «{cliente.Nombre}» creado correctamente.";
            return RedirectToAction(nameof(Index)); //así avisa si se cambia el nombre del método
        }

        //Editar un cliente
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Cliente? cliente = _clienteRepository.GetClienteById(id);

            if (cliente is null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                _clienteRepository.Update(cliente);
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                ModelState.AddModelError(nameof(Cliente.Email), "Ya existe otro cliente con ese email.");
                return View(cliente);
            }
            TempData["Mensaje"] = $"Cliente «{cliente.Nombre}» actualizado.";
            return RedirectToAction(nameof(Index));
        }

        //Eliminar un cliente
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!EsAdmin())
            {
                TempData["Error"] = "Solo un administrador puede eliminar clientes.";
                return RedirectToAction(nameof(Index));
            }

            Cliente? cliente = _clienteRepository.GetClienteById(id);

            if (cliente is null)
            {
                return NotFound();
            }

            return View(cliente);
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
                _clienteRepository.Delete(id);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                Cliente? cliente = _clienteRepository.GetClienteById(id);
                ModelState.AddModelError("", "No se puede eliminar: el cliente tiene reservas asociadas.");
                return View("Delete", cliente);
            }
            TempData["Mensaje"] = "Cliente eliminado.";
            return RedirectToAction(nameof(Index));
        }

    }
}
