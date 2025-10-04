using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;

namespace RestauranteApp.Pages.Pedidos
{
    [Authorize]
    public class ConfirmacaoModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ConfirmacaoModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Pedido PedidoConfirmado { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
           
            PedidoConfirmado = await _context.Pedidos
                .Include(p => p.PedidoItens)
                .ThenInclude(pi => pi.ItemCardapio)
                .FirstOrDefaultAsync(p => p.PedidoId == id);

            if (PedidoConfirmado == null)
            {
                return NotFound(); 
            }

            return Page();
        }
    }
}