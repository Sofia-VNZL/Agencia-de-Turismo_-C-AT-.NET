using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class TesteLogModel : PageModel
    {
        public void OnGet()
        {
        }
        [BindProperty]
        public string Mensagem { get; set; }

        public List<string> LogsEmMemoria { get; set; } = new();

        public void OnPost()
        {
            Action<string> logDelegate = null;
            logDelegate += Services.Logger.LogToConsole;
            logDelegate += Services.Logger.LogToFile;
            logDelegate += Services.Logger.LogToMemory;

            logDelegate(Mensagem ?? "Reserva criada!");

            LogsEmMemoria = Services.Logger.obterLogsMemoria();
        }


    }

}

