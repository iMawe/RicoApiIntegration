
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Rico.ApiIntegration.Configuration;
using Rico.ApiIntegration.Presentation;
using Rico.ApiIntegration.Services;

var builder = Host.CreateApplicationBuilder(args);

// 1. Leer configuración
var apiSettings = builder.Configuration
    .GetSection("Avihub")
    .Get<ApiSettings>()
    ?? throw new InvalidOperationException(
        "No se encontró la configuración de Avihub.");

// 2. Registrar el cliente HTTP
builder.Services.AddHttpClient<IAvihubClient, AvihubClient>(
    client =>
    {
        client.BaseAddress = new Uri(apiSettings.BaseUrl);

        client.DefaultRequestHeaders.Add(
            "Accept",
            "application/json");

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                apiSettings.Token);

        client.Timeout = TimeSpan.FromSeconds(30);
    });

// 3. Registrar presentación
builder.Services.AddTransient<ConsolePrinter>();

// 4. Construir aplicación
using var host = builder.Build();

// 5. Ejecutar integración
try
{
    var apiClient = host.Services.GetRequiredService<IAvihubClient>();

    var printer = host.Services.GetRequiredService<ConsolePrinter>();

    Console.WriteLine("Consultando equipos en Avihub...\n");

    var result = await apiClient.GetEquipmentsAsync();

    printer.PrintEquipments(result);
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Error de comunicación HTTP: {ex.Message}");
}
catch (TaskCanceledException)
{
    Console.WriteLine("La solicitud fue cancelada o excedió el tiempo límite.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error inesperado: {ex.Message}");
}

Console.WriteLine("\nProceso finalizado.");
