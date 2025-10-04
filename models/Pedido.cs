using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;  
using System;

 
namespace RestauranteApp.Models
{
    public class Pedido
    {
        public int PedidoId { get; set; } 

       
        public string AppUserId { get; set; }

        public DateTime DataHora { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal ValorTotal { get; set; }
     
        public virtual AppUser AppUser { get; set; }

        public virtual Atendimento Atendimento { get; set; }

       
        public virtual ICollection<PedidoItem> PedidoItens { get; set; }

        
        public Pedido()
        {
            PedidoItens = new HashSet<PedidoItem>();
        }
    }
}