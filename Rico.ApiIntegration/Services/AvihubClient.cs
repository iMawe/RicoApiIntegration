using Rico.ApiIntegration.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Rico.ApiIntegration.Services;

public class AvihubClient : IAvihubClient
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AvihubClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<Equipment>> GetEquipmentsAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            "equipments",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new HttpRequestException(
                $"Error al consultar equipments. " +
                $"HTTP {(int)response.StatusCode} " +
                $"({response.StatusCode}). " +
                $"Detalle: {errorContent}",
                null,
                response.StatusCode);
        }

        var result = await response.Content.ReadFromJsonAsync
            <ApiResponse<Equipment>>(
                JsonOptions,
                cancellationToken);

        return result ?? throw new InvalidOperationException(
            "La API devolvió una respuesta JSON vacía.");
    }
}
