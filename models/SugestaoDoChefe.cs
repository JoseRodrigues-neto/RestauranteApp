using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public class SugestaoDoChefe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ItemCardapioId { get; set; }

        [Required]
        public DateTime Dia { get; set; }

        // Relacionamento 1-1 com ItemCardapio
        public virtual ItemCardapio ItemCardapio { get; set; }
    }
}