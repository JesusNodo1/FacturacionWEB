using Syncfusion.Licensing;
using FacturacionWEB;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Timeout de 30 minutos
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// Licencia de Syncfusion
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBMAY9C3t2XFhhQlJHfV5AQmBIYVp/TGpJfl96cVxMZVVBJAtUQF1hT35SdkNiWH1ZdXNQQ2hbWkZ/");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Middleware de autorización personalizado
app.Use(async (context, next) =>
{
    var path = context.Request.Path;

    // Rutas que NO requieren autenticación
    var publicPaths = new[] { "/iniciosesion", "/inicioSesion", "/css", "/js", "/img", "/lib" };
    var isPublicPath = publicPaths.Any(p => path.ToString().StartsWith(p, StringComparison.OrdinalIgnoreCase));

    if (!isPublicPath)
    {
        var isLoggedIn = context.Session.GetString("UsuarioLogueado") == "true";

        if (!isLoggedIn)
        {
            context.Response.Redirect("/InicioSesion");
            return;
        }
    }

    await next();
});

app.UseAuthorization();
app.MapRazorPages();

// Redirección de la raíz con lógica de sesión
app.MapGet("/", context =>
{
    var session = context.Session;
    var isLoggedIn = session.GetString("UsuarioLogueado") == "true";

    if (isLoggedIn)
    {
        context.Response.Redirect("/Index");
    }
    else
    {
        context.Response.Redirect("/InicioSesion");
    }

    return Task.CompletedTask;
});

// Ruta para cerrar sesión (opcional pero recomendado)
app.MapGet("/CerrarSesion", async context =>
{
    context.Session.Clear();
    context.Response.Redirect("/InicioSesion");
});

app.Run();