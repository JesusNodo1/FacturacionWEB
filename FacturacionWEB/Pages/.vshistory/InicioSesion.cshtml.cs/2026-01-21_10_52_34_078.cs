using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionWEB.Pages
{
    public class InicioSesionModel : PageModel
    {
        [BindProperty]
        public string Usuario { get; set; } = "";

        [BindProperty]
        public string Codigo { get; set; } = "";

        public string Mensaje { get; set; } = "";

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == "true")
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            // Credenciales temporalmente
            var usuariosValidos = new Dictionary<string, string>
            {
                { "admin", "1234" },
                { "vendedor", "abcd" }
            };

            if (usuariosValidos.ContainsKey(Usuario) &&
                usuariosValidos[Usuario] == Codigo)
            {
               
                HttpContext.Session.SetString("UsuarioLogueado", "true");
                HttpContext.Session.SetString("NombreUsuario", Usuario);

                return RedirectToPage("/Index");
            }
            else
            {
                Mensaje = "Usuario o código incorrectos";
                return Page();
            }
        }
    }
}