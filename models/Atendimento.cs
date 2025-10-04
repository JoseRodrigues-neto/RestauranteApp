using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public abstract class Atendimento
    {
        [Key]
        public int Id { get; set; }

        // Relacionamento 1-1 com Pedido (o Pedido é o principal)
        public int PedidoId { get; set; }
        public virtual Pedido Pedido { get; set; }
    }
}