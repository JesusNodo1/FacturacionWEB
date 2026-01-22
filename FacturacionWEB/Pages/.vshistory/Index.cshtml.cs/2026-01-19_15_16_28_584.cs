using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace FacturacionWEB.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreUsuario { get; set; } = "";
        public DateTime FechaActual { get; set; }

        public IActionResult OnGet()
        {
            // Verificar si el usuario está logueado
            if (HttpContext.Session.GetString("UsuarioLogueado") != "true")
            {
                return RedirectToPage("/InicioSesion");
            }

            // Obtener información del usuario
            NombreUsuario = HttpContext.Session.GetString("NombreUsuario") ?? "Usuario";
            FechaActual = DateTime.Now;

            return Page();
        }

        // Método para obtener estadísticas (podrías expandir esto)
        public JsonResult OnGetEstadisticas()
        {
            // En una app real, aquí obtendrías datos de una base de datos
            var estadisticas = new
            {
                ventasHoy = 1250.75m,
                facturasHoy = 3,
                productosRegistrados = 15,
                clientesRegistrados = 8,
                fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
            };

            return new JsonResult(estadisticas);
        }
    }
}