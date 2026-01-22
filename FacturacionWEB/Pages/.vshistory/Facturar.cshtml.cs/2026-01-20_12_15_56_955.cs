using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionWEB.Pages
{
    public class FacturarModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Verificar si el usuario está logueado
            if (HttpContext.Session.GetString("UsuarioLogueado") != "true")
            {
                return RedirectToPage("/InicioSesion");
            }

            return Page();
        }
    }
}