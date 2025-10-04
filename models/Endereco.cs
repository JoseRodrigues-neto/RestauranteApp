using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public class Endereco
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Rua { get; set; }

        [StringLength(20)]
        public string Numero { get; set; }

        [StringLength(100)]
        public string Bairro { get; set; }

        [Required]
        [StringLength(100)]
        public string Cidade { get; set; }

        [Required]
        [StringLength(2)]
        public string Estado { get; set; }

        [StringLength(10)]
        public string CEP { get; set; }

        // Relacionamento 1-N com Usuário
        [Required]
        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }
    }
}