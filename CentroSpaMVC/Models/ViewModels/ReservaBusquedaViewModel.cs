using Microsoft.AspNetCore.Mvc.Rendering;

namespace CentroSpaMVC.Models.ViewModels
{
    public class ReservaBusquedaViewModel
    {
        public int? ClienteId { get; set; }                               // el cliente elegido (null = aún no ha buscado)
        public IEnumerable<SelectListItem> Clientes { get; set; } = [];    // para el desplegable
        public List<Reserva> Reservas { get; set; } = [];                  // los resultados
    }
}