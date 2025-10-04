using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteApp.Data;
using RestauranteApp.Models;
using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Pages.Reservas
{
    [Authorize]
    public class AgendarModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AgendarModel(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public InputReservaModel Input { get; set; }

        public SelectList MesasDisponiveis { get; set; }

       
        [TempData]
        public string StatusMessage { get; set; }

        public void OnGet()
        {
            MesasDisponiveis = new SelectList(_context.Mesas, "Id", "Numero");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                OnGet(); 
                return Page();
            }

            var horaMinima = new TimeSpan(19, 0, 0);
            var horaMaxima = new TimeSpan(22, 0, 0);
            if (Input.HoraReserva < horaMinima || Input.HoraReserva > horaMaxima)
            {
                ModelState.AddModelError("Input.HoraReserva", "As reservas só podem ser feitas entre 19:00 e 22:00.");
            }

        
            var dataHoraReserva = Input.DataReserva.Add(Input.HoraReserva);
            if (dataHoraReserva < DateTime.Now)
            {
                ModelState.AddModelError("Input.DataReserva", "A data e hora da reserva devem ser no futuro.");
            }

           
            bool mesaOcupada = _context.Reservas.Any(r => r.MesaId == Input.MesaId && r.DataHoraReserva.Date == Input.DataReserva.Date);
            if (mesaOcupada)
            {
                ModelState.AddModelError("Input.MesaId", "Esta mesa já possui uma reserva para este dia.");
            }

            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            var reserva = new Reserva
            {
                AppUserId = user.Id,
                MesaId = Input.MesaId,
                DataHoraReserva = dataHoraReserva,
                QuantidadePessoas = Input.QuantidadePessoas,
                CodigoConfirmacao = Guid.NewGuid().ToString().Substring(0, 6).ToUpper()
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            StatusMessage = $"Reserva confirmada com sucesso! Seu código é: {reserva.CodigoConfirmacao}";

            return RedirectToPage();
        }
    }

    public class InputReservaModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime DataReserva { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan HoraReserva { get; set; } = new TimeSpan(19, 0, 0);

        [Required]
        [Range(1, 10, ErrorMessage = "A reserva deve ser para no mínimo 1 e no máximo 10 pessoas.")]
        public int QuantidadePessoas { get; set; }

        [Required(ErrorMessage = "Por favor, selecione uma mesa.")]
        [Display(Name = "Mesa")]
        public int MesaId { get; set; }
    }
}