using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Pages.Mine
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public UsuarioLogin Usuario { get; set; }

        public string Mensagem { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Usuario.Nome == "admin" && Usuario.Senha == "123")
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, Usuario.Nome) };
                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync("CookieAuth", principal);

                
                return RedirectToPage("/Mine/Index");
            }

            
            Mensagem = "Login inválido!";
            return Page();
        }


    }

}
