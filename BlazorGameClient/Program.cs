using BlazorGameClient.Services;
using BlazorGameClient.Interfaces;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configurar HttpClient con la URL base de la API
var apiUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5144/api";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiUrl) });

// Registrar servicios
builder.Services.AddScoped<IProductoService, ProductoService>();

// Agregar soporte para localización
builder.Services.AddLocalization();

await builder.Build().RunAsync();
