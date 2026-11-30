using System.ComponentModel.DataAnnotations;
using System.Resources;

namespace CentroSpaMVC.Models
{
    public class Cliente
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]

        [StringLength(15)]
        public string Telefono { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        //1 cliente varias experiencias
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
