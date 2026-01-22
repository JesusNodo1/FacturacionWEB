using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionWEB.Pages
{
    public class ProductosModel : PageModel
    {
        private readonly ILogger<ProductosModel> _logger;

        public ProductosModel(ILogger<ProductosModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Método GET para cargar la página
            _logger.LogInformation("Página de Productos cargada");
        }

        // Aquí podrías agregar métodos POST para manejar formularios
        // cuando quieras hacerlo funcional con backend

        /*
        public IActionResult OnPostAgregarProducto([FromBody] ProductoViewModel producto)
        {
            // Lógica para agregar producto
            return new JsonResult(new { success = true });
        }

        public IActionResult OnPostEditarProducto([FromBody] ProductoViewModel producto)
        {
            // Lógica para editar producto
            return new JsonResult(new { success = true });
        }

        public IActionResult OnPostEliminarProducto(int id)
        {
            // Lógica para eliminar producto
            return new JsonResult(new { success = true });
        }
        */
    }

    // Clase ViewModel para productos (cuando sea funcional)
    public class ProductoViewModel
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
    }
}