using Syncfusion.Licensing;
using FacturacionWEB;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); 
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services.AddHttpContextAccessor();

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBMAY9C3t2XFhhQlJHfV5AQmBIYVp/TGpJfl96cVxMZVVBJAtUQF1hT35SdkNiWH1ZdXNQQ2hbWkZ/");

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.MimeTypes = new[]
    {
        "text/plain",
        "text/html",
        "text/css",
        "application/javascript",
        "text/javascript",
        "application/json",
        "application/manifest+json"
    };
});

var app = builder.Build();

app.UseResponseCompression();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        const int durationInSeconds = 60 * 60 * 24 * 365; 
        ctx.Context.Response.Headers.Append(
            "Cache-Control",
            $"public, max-age={durationInSeconds}, immutable");
    }
});
app.UseRouting();
app.UseSession();

app.Use(async (context, next) =>
{
    var path = context.Request.Path;

    var publicPaths = new[]
    {
        "/iniciosesion",
        "/inicioSesion",
        "/css",
        "/js",
        "/img",
        "/lib",
        "/service-worker.js", 
        "/manifest.json",      
        "/offline.html",      
        "/icons"              
    };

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

app.MapGet("/service-worker.js", async context =>
{
    context.Response.ContentType = "application/javascript";
    await context.Response.SendFileAsync("wwwroot/service-worker.js");
});

app.MapGet("/manifest.json", async context =>
{
    context.Response.ContentType = "application/manifest+json";
    await context.Response.SendFileAsync("wwwroot/manifest.json");
});

app.MapGet("/offline.html", async context =>
{
    await context.Response.SendFileAsync("wwwroot/offline.html");
});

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

app.MapGet("/CerrarSesion", async context =>
{
    context.Session.Clear();

    
    context.Response.Headers.Append("Clear-Site-Data", "\"cache\"");

    context.Response.Redirect("/InicioSesion");
});


app.MapGet("/pwa-status", async context =>
{
    var html = """
    <!DOCTYPE html>
    <html>
    <head>
        <title>Estado PWA</title>
        <style>
            body { font-family: Arial, sans-serif; margin: 20px; }
            .status { padding: 10px; margin: 10px 0; border-radius: 5px; }
            .ok { background: #d4edda; color: #155724; }
            .warning { background: #fff3cd; color: #856404; }
            .error { background: #f8d7da; color: #721c24; }
            ul { list-style: none; padding: 0; }
            li { margin: 5px 0; }
        </style>
    </head>
    <body>
        <h1>Estado de la PWA</h1>
        <div class="status ok" id="serviceWorkerStatus">Cargando...</div>
        <div class="status ok" id="manifestStatus">Cargando...</div>
        <div class="status ok" id="installStatus">Cargando...</div>
        <div class="status ok" id="cacheStatus">Cargando...</div>
        
        <h2>Datos de Sesión</h2>
        <ul>
            <li>Usuario Logueado: <strong>REPLACE_SESSION_STATUS</strong></li>
            <li>Session ID: <strong>REPLACE_SESSION_ID</strong></li>
            <li>Timeout: <strong>30 minutos</strong></li>
        </ul>
        
        <h2>Acciones</h2>
        <button onclick="unregisterServiceWorker()">Eliminar Service Worker</button>
        <button onclick="clearCache()">Limpiar Cache</button>
        <button onclick="checkUpdate()">Buscar Actualizaciones</button>
        
        <script>
            // Verificar Service Worker
            if ('serviceWorker' in navigator) {
                navigator.serviceWorker.getRegistration().then(reg => {
                    if (reg) {
                        document.getElementById('serviceWorkerStatus').innerHTML = 
                            '✓ Service Worker registrado: ' + reg.scope;
                    } else {
                        document.getElementById('serviceWorkerStatus').className = 'status warning';
                        document.getElementById('serviceWorkerStatus').innerHTML = 
                            '⚠ Service Worker no registrado';
                    }
                });
            } else {
                document.getElementById('serviceWorkerStatus').className = 'status error';
                document.getElementById('serviceWorkerStatus').innerHTML = 
                    '✗ Service Worker no soportado';
            }
            
            // Verificar Manifest
            if (window.matchMedia('(display-mode: standalone)').matches) {
                document.getElementById('manifestStatus').innerHTML = 
                    '✓ Aplicación instalada como PWA';
            } else if (window.navigator.standalone) {
                document.getElementById('manifestStatus').innerHTML = 
                    '✓ Aplicación instalada (iOS)';
            } else {
                document.getElementById('manifestStatus').innerHTML = 
                    '✓ Manifest cargado correctamente';
            }
            
            // Verificar instalación
            window.addEventListener('beforeinstallprompt', (e) => {
                document.getElementById('installStatus').innerHTML = 
                    '✓ Listo para instalar';
            });
            
            // Verificar cache
            if ('caches' in window) {
                caches.keys().then(cacheNames => {
                    document.getElementById('cacheStatus').innerHTML = 
                        '✓ Cache disponible: ' + cacheNames.length + ' caches';
                });
            }
            
            // Funciones de utilidad
            async function unregisterServiceWorker() {
                if ('serviceWorker' in navigator) {
                    const registrations = await navigator.serviceWorker.getRegistrations();
                    for (let registration of registrations) {
                        await registration.unregister();
                        console.log('Service Worker desregistrado');
                    }
                    alert('Service Worker eliminado. Recarga la página.');
                }
            }
            
            async function clearCache() {
                if ('caches' in window) {
                    const cacheNames = await caches.keys();
                    for (let cacheName of cacheNames) {
                        await caches.delete(cacheName);
                    }
                    alert('Cache limpiado: ' + cacheNames.length + ' caches eliminados');
                }
            }
            
            function checkUpdate() {
                if ('serviceWorker' in navigator) {
                    navigator.serviceWorker.getRegistration().then(reg => {
                        if (reg) {
                            reg.update();
                            alert('Buscando actualizaciones...');
                        }
                    });
                }
            }
        </script>
    </body>
    </html>
    """;

    var session = context.Session;
    var isLoggedIn = session.GetString("UsuarioLogueado") == "true";
    var sessionId = session.Id;

    html = html.Replace("REPLACE_SESSION_STATUS", isLoggedIn ? "Sí" : "No");
    html = html.Replace("REPLACE_SESSION_ID", sessionId ?? "No disponible");

    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync(html);
});

app.MapGet("/update-sw", async context =>
{
    context.Response.ContentType = "application/javascript";
    await context.Response.WriteAsync(@"
        if ('serviceWorker' in navigator) {
            navigator.serviceWorker.getRegistration().then(reg => {
                if (reg) {
                    reg.update().then(() => {
                        alert('Service Worker actualizado');
                    });
                }
            });
        }
    ");
});

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");

    if (context.Request.Path.Value.EndsWith("/service-worker.js"))
    {
        context.Response.Headers.Append("Service-Worker-Allowed", "/");
        context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
    }

    await next();
});

app.Run();