using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;

namespace RestauranteApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public SugestaoDoChefe SugestaoAlmoco { get; set; }
        public SugestaoDoChefe SugestaoJantar { get; set; }

        public async Task OnGetAsync()
        {
            var hoje = DateTime.Today;

            SugestaoAlmoco = await _context.SugestoesDoChefe
                .Include(s => s.ItemCardapio) 
                .FirstOrDefaultAsync(s => s.Dia.Date == hoje && s.ItemCardapio.Periodo == Periodo.Almoço);

           
            SugestaoJantar = await _context.SugestoesDoChefe
                .Include(s => s.ItemCardapio) 
                .FirstOrDefaultAsync(s => s.Dia.Date == hoje && s.ItemCardapio.Periodo == Periodo.Jantar);
        }
    }
}