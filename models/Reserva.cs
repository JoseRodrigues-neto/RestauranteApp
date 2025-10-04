using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DataHoraReserva { get; set; }

        [Required]
        public int QuantidadePessoas { get; set; }

        [StringLength(10)]
        public string CodigoConfirmacao { get; set; }

        // --- Relacionamentos ---

        // Relacionamento 1-N com Usuário
        [Required]
        public string AppUserId { get; set; } // Chave estrangeira para IdentityUser
        public virtual AppUser AppUser { get; set; }

        // Relacionamento 1-N com Mesa
        [Required]
        public int MesaId { get; set; }
        public virtual Mesa Mesa { get; set; }
    }
}