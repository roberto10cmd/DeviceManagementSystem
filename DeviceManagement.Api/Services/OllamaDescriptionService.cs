using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Models;
using Microsoft.Extensions.Options;

namespace DeviceManagement.Api.Services;

public class OllamaDescriptionService : IAiDescriptionService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaSettings _settings;
    private readonly ILogger<OllamaDescriptionService> _logger;

    public OllamaDescriptionService(
        HttpClient httpClient,
        IOptions<OllamaSettings> options,
        ILogger<OllamaDescriptionService> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<string> GenerateDescriptionAsync(GenerateDeviceDescriptionRequest request, CancellationToken cancellationToken = default)
    {
        var fallback = BuildFallbackDescription(request);

        try
        {
            var prompt = BuildPrompt(request);

            var payload = new OllamaGenerateRequest
            {
                Model = _settings.Model,
                Prompt = prompt,
                Stream = false
            };

            using var response = await _httpClient.PostAsJsonAsync("api/generate", payload, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "Ollama generate failed. Status: {StatusCode}, Model: {Model}, Response: {ErrorResponse}",
                    (int)response.StatusCode,
                    _settings.Model,
                    error);
                return fallback;
            }

            var body = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellationToken: cancellationToken);
            var generated = body?.Response?.Trim();

            if (string.IsNullOrWhiteSpace(generated))
            {
                return fallback;
            }

            return generated;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ollama generate request failed. Model: {Model}", _settings.Model);
            return fallback;
        }
    }

    private static string BuildPrompt(GenerateDeviceDescriptionRequest request)
    {
        return $"""
Write one concise business-friendly sentence (max 25 words) describing this mobile device.
Include manufacturer, device type, operating system, and practical business suitability.
Do not use bullet points.

Name: {request.Name}
Manufacturer: {request.Manufacturer}
Type: {request.Type}
OS: {request.OperatingSystem} {request.OsVersion}
RAM: {request.RamAmountMB} MB
Processor: {request.Processor}
""";
    }

    private static string BuildFallbackDescription(GenerateDeviceDescriptionRequest request)
    {
        var ramGb = Math.Max(1, request.RamAmountMB / 1024);
        return $"A {request.Type.ToLowerInvariant()} from {request.Manufacturer} running {request.OperatingSystem} {request.OsVersion}, with {ramGb}GB RAM and {request.Processor}, suitable for daily business use.";
    }

    private sealed class OllamaGenerateRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = null!;

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; } = null!;

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    private sealed class OllamaGenerateResponse
    {
        [JsonPropertyName("response")]
        public string? Response { get; set; }
    }
}