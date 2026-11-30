using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroSpaMVC.Models
{
    public class Reserva
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Elige un cliente.")]
        public int ClienteId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Elige una experiencia.")]
        public int ExperienciaId { get; set; }

        [Required]
        public DateOnly Fecha { get; set; }

        [Required]
        public TimeOnly Hora { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Introduce mínimo a una persona.")]
        [Display(Name = "Personas")]
        public int NumeroPersonas { get; set; }

        [Required]
        [StringLength(20)]
        [AllowedValues("Pendiente", "Confirmada", "Cancelada", "Completada")]
        public string Estado { get; set; } = "Pendiente";

        //Objetos que lo componen

        [ForeignKey(nameof(ClienteId))] //Solo para EF. Le indicaría que el cliente es el que indica Cliente id)
        public Cliente? Cliente { get; set; }

        [ForeignKey(nameof(ExperienciaId))]
        public Experiencia? Experiencia { get; set; }
    }
}
