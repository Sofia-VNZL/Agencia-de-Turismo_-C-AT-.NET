using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sofia_Castro_DR4_AT.Data;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class DetailsModel : PageModel
    {
        private readonly Sofia_Castro_DR4_AT.Data.AgenciaTurismoContext _context;

        public DetailsModel(Sofia_Castro_DR4_AT.Data.AgenciaTurismoContext context)
        {
            _context = context;
        }

        public Reserva Reserva { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (reserva == null)
            {
                return NotFound();
            }
            else
            {

                Reserva = reserva;
            }
            return Page();
        }
    }

}
