using CentroSpaMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace CentroSpaMVC.Controllers
{
    public class CuentaController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string nombre, string rol)
        {
            if (string.IsNullOrWhiteSpace(nombre) || (rol != "Admin" && rol != "Recepcion"))
            {
                ModelState.AddModelError("", "Escribe tu nombre y elige un rol.");
                return View();
            }

            // Guardar en la sesión
            HttpContext.Session.SetString(ClavesSesion.Nombre, nombre.Trim());
            HttpContext.Session.SetString(ClavesSesion.Rol, rol);

            TempData["Mensaje"] = $"Bienvenido, {nombre.Trim()}.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();   // vacía toda la taquilla
            TempData["Mensaje"] = "Has cerrado la sesión.";
            return RedirectToAction("Index", "Home");
        }
    }
}