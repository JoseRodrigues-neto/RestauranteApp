using RestauranteApp.Models;

namespace RestauranteApp.Services
{

    public class PedidoDto
    {
        public string AppUserId { get; set; }
        public Dictionary<int, int> ItensEQuantidades { get; set; } 
        public Atendimento AtendimentoInfo { get; set; }
    }

    public interface IPedidoService
    {
      
        Task<Pedido> CriarPedidoAsync(PedidoDto pedidoDto);
    }
}