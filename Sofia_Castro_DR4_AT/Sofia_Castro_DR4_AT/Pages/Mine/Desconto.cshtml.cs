using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Services;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class DescontoModel : PageModel
    {
        public void OnGet()
        {
        }
        [BindProperty]
        public decimal PrecoOriginal { get; set; }

        public decimal PrecoComDesconto { get; set; }

        public void OnPost()
        {
            CalculateDelegate calcular = Desconto.AplicarDesconto;
            PrecoComDesconto = calcular(PrecoOriginal);
        }

    }
}
