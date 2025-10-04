using System.ComponentModel.DataAnnotations.Schema;

namespace RestauranteApp.Models
{
    public class AtendimentoDeliveryProprio : Atendimento
    {
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TaxaFixa { get; set; }
    }
}