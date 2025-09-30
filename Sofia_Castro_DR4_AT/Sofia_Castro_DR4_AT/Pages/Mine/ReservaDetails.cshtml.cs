using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Data;
using Sofia_Castro_DR4_AT.Models;
using Microsoft.EntityFrameworkCore;
using Sofia_Castro_DR4_AT.Services;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class ReservaDetailsModel : PageModel
    {
        

        private readonly AgenciaTurismoContext _context;

        public ReservaDetailsModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public Reserva Reserva { get; set; }
        public decimal ValorComDesconto { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Reserva = await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                    .ThenInclude(p => p.Destinos)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (Reserva == null)
            {
                return NotFound();
            }

            CalculateDelegate calcular = Desconto.AplicarDesconto;
            ValorComDesconto = calcular(Reserva.PacoteTuristico.Preco);

            return Page();
        }

    }
}
