using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;
using RestauranteApp.Services;
using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Pages.Pedidos
{
    [Authorize]
    public class FazerPedidoModel : PageModel
    {
        private readonly IPedidoService _pedidoService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public FazerPedidoModel(IPedidoService pedidoService, ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _pedidoService = pedidoService;
            _context = context;
            _userManager = userManager;
        }

      
        public List<ItemCardapio> ItensDoCardapio { get; set; } = new List<ItemCardapio>();
        public SugestaoDoChefe? SugestaoDoDia { get; set; }
        public Periodo PeriodoAtual { get; private set; }

  
        [BindProperty]
        public InputModel Input { get; set; }

        public async Task OnGetAsync(int? itemId)
        {
            Input = new InputModel(); 

           
            PeriodoAtual = DateTime.Now.Hour < 16 ? Periodo.Almoço : Periodo.Jantar;

            ItensDoCardapio = await _context.ItensCardapio
                .Where(i => i.Periodo == PeriodoAtual)
                .OrderBy(i => i.Nome)
                .ToListAsync();

            SugestaoDoDia = await _context.SugestoesDoChefe
                .Include(s => s.ItemCardapio)
                .FirstOrDefaultAsync(s => s.Dia.Date == DateTime.Today.Date && s.ItemCardapio.Periodo == PeriodoAtual);

            if (itemId.HasValue)
            {
                if (ItensDoCardapio.Any(i => i.Id == itemId.Value))
                {
                   
                    Input.Quantidades[itemId.Value] = 1;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {

            var itensComQuantidade = Input.Quantidades.Where(kvp => kvp.Value > 0).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            if (!itensComQuantidade.Any())
            {
                ModelState.AddModelError(string.Empty, "Você precisa selecionar a quantidade de pelo menos um item.");
            }

            if (!ModelState.IsValid)
            {
                await OnGetAsync(null); 
                return Page();
            }

            var userId = _userManager.GetUserId(User);
            var pedidoDto = new PedidoDto
            {
                AppUserId = userId,
                ItensEQuantidades = itensComQuantidade,
                AtendimentoInfo = CriarAtendimento(Input.TipoAtendimento)
            };

            try
            {
                var novoPedido = await _pedidoService.CriarPedidoAsync(pedidoDto);
                return RedirectToPage("./Confirmacao", new { id = novoPedido.PedidoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao processar seu pedido: " + ex.Message);
                await OnGetAsync(null);
                return Page();
            }
        }

        private Atendimento CriarAtendimento(string tipo)
        {
            switch (tipo)
            {
                case "DeliveryProprio":
                    return new AtendimentoDeliveryProprio();
                case "DeliveryApp":
                  
                    return new AtendimentoDeliveryAplicativo { ParceiroAppId = 1 };
                case "Presencial":
                default:
                    return new AtendimentoPresencial { NumeroMesa = 0 };
            }
        }
    }

    public class InputModel
    {
        [Required]
        public string TipoAtendimento { get; set; }
        public Dictionary<int, int> Quantidades { get; set; } = new Dictionary<int, int>();
    }
}