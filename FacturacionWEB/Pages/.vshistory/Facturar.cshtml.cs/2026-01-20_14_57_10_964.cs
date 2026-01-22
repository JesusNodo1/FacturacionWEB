using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionWEB.Pages
{
    public class FacturarModel : PageModel
    {

        public string PuntoExpedicion { get; set; } = "001";
        public string NumeroTimbrado { get; set; } = "12345678";
        public string RazonSocialEmpresa { get; set; } = "MI EMPRESA S.A.";
        public string RucEmpresa { get; set; } = "80012345-7";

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