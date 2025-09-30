using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Data;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class CreateDestinoModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public void OnGet()
        {
        }

        public CreateDestinoModel(AgenciaTurismoContext context)
        {
            _context = context;
        }


        [BindProperty]
        public Destino Destino { get; set; }
         
        public string Mensagem { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Mensagem = "Preencha todos os campos corretamente!!! ";
                return Page();
            }

            _context.Destinos.Add(Destino);
            _context.SaveChanges();
             

            Mensagem = "Destino cadastrado com sucesso!";
            return Page();
        }


    }
}




