using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MonitorAgent.Models;

namespace MonitorAgent.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiClient> _logger;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public ApiClient(HttpClient http, ILogger<ApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<AgentRegisterResponse?> RegisterAsync(AgentRegisterRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/agent/register", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AgentRegisterResponse>(JsonOpts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to register agent");
            return null;
        }
    }

    public async Task<bool> SendMetricAsync(string apiKey, MetricPayload payload)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/metrics")
            {
                Content = JsonContent.Create(payload)
            };
            request.Headers.Add("X-Api-Key", apiKey);
            var response = await _http.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send metrics");
            return false;
        }
    }
}
