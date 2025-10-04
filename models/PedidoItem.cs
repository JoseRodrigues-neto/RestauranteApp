using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestauranteApp.Models
{
    // Tabela de junção para o relacionamento N-N entre Pedido e ItemCardapio
    public class PedidoItem
    {
        public int PedidoId { get; set; }
        public virtual Pedido Pedido { get; set; }

        public int ItemCardapioId { get; set; }
        public virtual ItemCardapio ItemCardapio { get; set; }

        // --- Dados extras específicos da relação ---
        [Required]
        public int Quantidade { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal PrecoNoMomento { get; set; } // Armazena o preço com desconto, se houver
    }
}