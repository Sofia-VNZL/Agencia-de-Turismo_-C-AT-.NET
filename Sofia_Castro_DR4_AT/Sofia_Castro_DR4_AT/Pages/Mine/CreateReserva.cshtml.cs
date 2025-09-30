using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Data;
using Sofia_Castro_DR4_AT.Models;
using Sofia_Castro_DR4_AT.Services;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class CreateReservaModel : PageModel
    {
        public void OnGet()
        {
        }

        private readonly AgenciaTurismoContext _context;

        public CreateReservaModel(AgenciaTurismoContext context)
        {
            _context = context;
        }


        [BindProperty]
        public Reserva Reserva { get; set; }

        public string Mensagem { get; set; }

        public IActionResult OnPost()
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($"Erro de validação : {error.ErrorMessage}");
            }

            if (!ModelState.IsValid)
            {
                Mensagem = "Por favor, preencha todos os campos corretamente!!!";
                return Page();
            }

            var cliente = _context.Clientes.Find(Reserva.ClienteId);
            var pacote = _context.PacotesTuristicos.Find(Reserva.PacoteTuristicoId);

            if (cliente == null || pacote == null)
            {
                Mensagem = "Cliente ou pacote não encontrado!";
                return Page();
            }


            var reservaExistente = _context.Reservas
                .FirstOrDefault(r => r.ClienteId == Reserva.ClienteId &&
                                     r.PacoteTuristicoId == Reserva.PacoteTuristicoId &&
                                     r.DataReserva.Date == Reserva.DataReserva.Date);

            if (reservaExistente != null)
            {
                Mensagem = "Este cliente já possui uma reserva para este pacote na mesma data";
                return Page();
            }

            _context.Reservas.Add(Reserva);
            _context.SaveChanges();

            Action<string> logDelegate = null;
            logDelegate += Logger.LogToConsole;
            logDelegate += Logger.LogToFile;
            logDelegate += Logger.LogToMemory;

            logDelegate($"Reserva criada: ClienteId={Reserva.ClienteId}, PacoteId={Reserva.PacoteTuristicoId}, Data={Reserva.DataReserva:dd/MM/yyyy}");

            Mensagem = "Reserva cadastrada com sucesso!";
            return Page();
              
        }

    }

}


