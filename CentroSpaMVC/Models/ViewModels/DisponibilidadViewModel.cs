using Microsoft.AspNetCore.Mvc.Rendering;

namespace CentroSpaMVC.Models.ViewModels
{
    public class DisponibilidadViewModel
    {
        // Lo que elige el usuario
        public int? ExperienciaId { get; set; }
        public DateOnly? Fecha { get; set; }
        public TimeOnly? Hora { get; set; }

        // Para el desplegable
        public IEnumerable<SelectListItem> Experiencias { get; set; } = [];

        // El resultado
        public Experiencia? ExperienciaElegida { get; set; }
        public int PlazasOcupadas { get; set; }

        // Propiedades calculadas: no se guardan, se deducen de las otras
        public bool HayResultado => ExperienciaElegida is not null;
        public int PlazasLibres => ExperienciaElegida is null
            ? 0
            : Math.Max(0, ExperienciaElegida.NumeroMaximoPersonas - PlazasOcupadas);
    }
}