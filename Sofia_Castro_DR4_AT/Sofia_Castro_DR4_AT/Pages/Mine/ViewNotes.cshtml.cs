using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class ViewNotesModel : PageModel
    {
        private readonly string pastaNotas;

        public ViewNotesModel(IWebHostEnvironment env)
        {
            pastaNotas = Path.Combine(env.WebRootPath, "files");
            Directory.CreateDirectory(pastaNotas);
        }

        [BindProperty]
        public string NotaTexto { get; set; }

        public List<string> ArquivosDisponiveis { get; set; } = new();
        public string Mensagem { get; set; }
        public string ConteudoArquivo { get; set; }
        public string NomeArquivo { get; set; }

        public void OnGet(string nomeArquivo)
        {
            ArquivosDisponiveis = Directory.GetFiles(pastaNotas, "*.txt")
                                           .Select(Path.GetFileName)
                                           .ToList();

            if (!string.IsNullOrEmpty(nomeArquivo))
            {
                NomeArquivo = nomeArquivo;
                var caminho = Path.Combine(pastaNotas, nomeArquivo);
                if (System.IO.File.Exists(caminho))
                {
                    ConteudoArquivo = System.IO.File.ReadAllText(caminho);
                }
            }
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(NotaTexto))
            {
                Mensagem = "A anotação não pode estar vazia.";

                OnGet(null); 
                return Page();
            }

            var nomeArquivo = $"nota_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            var caminho = Path.Combine(pastaNotas, nomeArquivo);
            System.IO.File.WriteAllText(caminho, NotaTexto);

            Mensagem = $"Anotação salva como {nomeArquivo}.";
            NotaTexto = string.Empty;

            OnGet(null); 
            return Page();  
        }

    }

}




