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

    public OllamaDescriptionService(HttpClient httpClient, IOptions<OllamaSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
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
        catch
        {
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