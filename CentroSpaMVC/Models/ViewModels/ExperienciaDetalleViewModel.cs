namespace CentroSpaMVC.Models.ViewModels
{
    public class ExperienciaDetalleViewModel
    {
        public Experiencia Experiencia { get; set; } = new();
        public List<Reserva> Reservas { get; set; } = [];
    }
}