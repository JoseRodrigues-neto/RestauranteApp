using System.ComponentModel.DataAnnotations.Schema;

namespace RestauranteApp.Models
{
    public class AtendimentoDeliveryAplicativo : Atendimento
    {
        [Column(TypeName = "decimal(10, 2)")]
        public decimal ComissaoParceiro { get; set; }

        // Relacionamento 1-N com ParceiroApp
        public int ParceiroAppId { get; set; }
        public virtual ParceiroApp ParceiroApp { get; set; }
    }
}