using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Data;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;
        public List<Destino> DestinosDisponiveis { get; set; }

        [BindProperty]
        public List<int> DestinoIds { get; set; } = new();


        public void OnGet()
        {
            DestinosDisponiveis = _context.Destinos.ToList();
        }
        public CreatePacoteTuristicoModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico Pacote { get; set; }

        public string Mensagem { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Mensagem = "Preencha todos os campos corretamente!!!";
                DestinosDisponiveis = _context.Destinos.ToList();
                return Page();
            }

            Pacote.Destinos = _context.Destinos
                .Where(d => DestinoIds.Contains(d.Id))
                .ToList();

            _context.PacotesTuristicos.Add(Pacote);
            _context.SaveChanges();


            Mensagem = "Pacote cadastrado com sucesso!";
            DestinosDisponiveis = _context.Destinos.ToList();
            return Page();
        }


    }
}
