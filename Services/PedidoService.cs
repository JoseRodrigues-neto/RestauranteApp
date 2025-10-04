using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;

namespace RestauranteApp.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly ApplicationDbContext _context;

        
        public PedidoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido> CriarPedidoAsync(PedidoDto pedidoDto)
        {
         
            if (pedidoDto == null || !pedidoDto.ItensEQuantidades.Any())
            {
                throw new ArgumentException("Dados do pedido inválidos.");
            }

            var idsDosItens = pedidoDto.ItensEQuantidades.Keys.ToList();
            var itensDoPedido = await _context.ItensCardapio
                                      .Where(i => idsDosItens.Contains(i.Id))
                                      .ToListAsync();

            var sugestaoDoDia = await _context.SugestoesDoChefe
                                      .FirstOrDefaultAsync(s => s.Dia.Date == DateTime.Today.Date);

            decimal subtotalItens = 0;
            var listaPedidoItens = new List<PedidoItem>();

            foreach (var item in itensDoPedido)
            {
                int quantidade = pedidoDto.ItensEQuantidades[item.Id];
                decimal precoFinalItem = item.PrecoBase;

                if (sugestaoDoDia != null && item.Id == sugestaoDoDia.ItemCardapioId)
                {
                    precoFinalItem *= 0.80m; 
                }

                subtotalItens += precoFinalItem * quantidade;

                listaPedidoItens.Add(new PedidoItem
                {
                    ItemCardapioId = item.Id,
                    Quantidade = quantidade,
                    PrecoNoMomento = precoFinalItem
                });
            }

            decimal taxaTotal = 0;
            if (pedidoDto.AtendimentoInfo is AtendimentoDeliveryProprio deliveryProprio)
            {
                deliveryProprio.TaxaFixa = 7.00m;
                taxaTotal = deliveryProprio.TaxaFixa;
            }
            else if (pedidoDto.AtendimentoInfo is AtendimentoDeliveryAplicativo deliveryApp)
            {
                deliveryApp.ComissaoParceiro = subtotalItens * 0.10m; 
                taxaTotal = deliveryApp.ComissaoParceiro;
            }

            var novoPedido = new Pedido
            {
                AppUserId = pedidoDto.AppUserId,
                DataHora = DateTime.Now,
                ValorTotal = subtotalItens + taxaTotal, /
                PedidoItens = listaPedidoItens,
                Atendimento = pedidoDto.AtendimentoInfo
            };

 
            _context.Pedidos.Add(novoPedido);
            await _context.SaveChangesAsync();

            return novoPedido;
        }
    }
}