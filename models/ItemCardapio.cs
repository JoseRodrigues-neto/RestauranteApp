using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestauranteApp.Models
{
    public enum Periodo { Almoço, Jantar }

    public class ItemCardapio
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [StringLength(500)]
        public string Descricao { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal PrecoBase { get; set; }

        [Required]
        public Periodo Periodo { get; set; }

        // --- Relacionamentos ---

        // Relacionamento N-N com Pedido (através da tabela de junção PedidoItem)
        public virtual ICollection<PedidoItem> PedidoItens { get; set; }

        // Relacionamento N-N com Ingrediente (através da tabela de junção ItemIngrediente)
        public virtual ICollection<ItemIngrediente> ItemIngredientes { get; set; }
    }
}