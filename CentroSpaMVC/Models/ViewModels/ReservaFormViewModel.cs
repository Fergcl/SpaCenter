using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CentroSpaMVC.Models.ViewModels
{
    public class ReservaFormViewModel
    {
        public Reserva Reserva { get; set; } = new();

        [ValidateNever]
        public IEnumerable<SelectListItem> Clientes { get; set; } = [];

        [ValidateNever]
        public IEnumerable<SelectListItem> Experiencias { get; set; } = [];

        [ValidateNever]
        public IEnumerable<SelectListItem> Estados { get; set; } = [];
    }
}