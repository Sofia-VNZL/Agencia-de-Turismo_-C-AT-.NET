using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sofia_Castro_DR4_AT.Data;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    [Authorize]

    public class IndexModel : PageModel
    {

        private readonly Sofia_Castro_DR4_AT.Data.AgenciaTurismoContext _context;

        public IndexModel(Sofia_Castro_DR4_AT.Data.AgenciaTurismoContext context)
        {
            _context = context;
        }

        public IList<Reserva> Reserva { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Reserva = await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                .Where(r => r.DeletedAt == null)
                .ToListAsync();
        }
    }
}
