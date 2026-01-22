using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionWEB.Pages
{
    public class SeleccionarProductosModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") != "true")
            {
                return RedirectToPage("/InicioSesion");
            }

            return Page();
        }
    }
}