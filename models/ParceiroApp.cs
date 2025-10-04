
using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models
{
    public class ParceiroApp
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        // Relacionamento 1-N para Atendimento
        public virtual ICollection<AtendimentoDeliveryAplicativo> Atendimentos { get; set; }
    }
}