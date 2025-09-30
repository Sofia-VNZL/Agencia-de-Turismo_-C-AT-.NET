using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Services;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class CalculoReservaModel : PageModel
    {
        [BindProperty]
        public int Dias { get; set; }

        [BindProperty]
        public int PrecoDiaria { get; set; }

        public decimal ValorTotal { get; set; }

        public void OnPost()
        {
            ValorTotal = CalculadoraReserva.CalcularTotal(Dias, PrecoDiaria);
        }

    }
}
