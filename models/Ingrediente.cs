using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public class Ingrediente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        // Relacionamento N-N com ItemCardapio
        public virtual ICollection<ItemIngrediente> ItemIngredientes { get; set; }
    }
}