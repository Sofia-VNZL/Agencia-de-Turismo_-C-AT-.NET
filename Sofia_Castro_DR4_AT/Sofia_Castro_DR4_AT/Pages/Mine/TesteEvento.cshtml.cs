using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class TesteEventoModel : PageModel
    {
        public void OnGet()
        {
        }

        [BindProperty]
        public int ReservasAtuais { get; set; }

        public string MensagemEvento { get; set; }

        public void OnPost()
        {
            var pacote = new PacoteTuristico
            {
                Titulo = "Pacote Teste",
                CapacidadeMaxima = 5
            };

            var reserva = new Reserva
            {
                PacoteTuristico = pacote
            };

            reserva.CapacityReached += msg =>
            {
                Console.WriteLine(msg);
                MensagemEvento = msg;
            };

            reserva.VerificarCapacidade(ReservasAtuais);
        }

    }
}
