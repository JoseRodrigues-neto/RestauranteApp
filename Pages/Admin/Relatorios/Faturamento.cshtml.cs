using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Pages.Admin.Relatorios
{
    public class FaturamentoModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public FaturamentoModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; } = DateTime.Today.AddMonths(-1);

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime DataFim { get; set; } = DateTime.Today;

        public List<FaturamentoViewModel> Resultado { get; set; }

        public async Task OnGetAsync()
        {
            Resultado = await _context.Pedidos
                .Include(p => p.Atendimento) 
                .Where(p => p.DataHora.Date >= DataInicio && p.DataHora.Date <= DataFim)
                .GroupBy(p => p.Atendimento.GetType().Name) 
                .Select(g => new FaturamentoViewModel
                {
                    TipoAtendimento = g.Key.Replace("Atendimento", ""),
                    TotalFaturado = g.Sum(p => p.ValorTotal)
                })
                .ToListAsync();
        }
    }

    public class FaturamentoViewModel
    {
        public string TipoAtendimento { get; set; }
        public decimal TotalFaturado { get; set; }
    }
}