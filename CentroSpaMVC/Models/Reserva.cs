using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroSpaMVC.Models
{
    public class Reserva
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int ExperienciaId { get; set; }

        [Required]
        public DateOnly Fecha { get; set; }

        [Required]
        public TimeOnly Hora { get; set; }

        [Required]
        public int NumeroPersonas { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente";

        //Objetos que lo componen

        [ForeignKey(nameof(ClienteId))] //Solo para EF. Le indicaría que el cliente es el que indica Cliente id)
        public Cliente? Cliente { get; set; }

        [ForeignKey(nameof(ExperienciaId))]
        public Experiencia? Experiencia { get; set; }
    }
}
