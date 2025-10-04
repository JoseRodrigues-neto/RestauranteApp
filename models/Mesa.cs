using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public class Mesa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Numero { get; set; }

        [Required]
        public int Capacidade { get; set; }

        // Relacionamento 1-N para Reservas
        public virtual ICollection<Reserva> Reservas { get; set; }
    }
}