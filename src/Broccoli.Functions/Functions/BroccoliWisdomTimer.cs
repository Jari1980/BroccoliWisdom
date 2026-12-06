using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace Broccoli.Functions.Functions;

public class BroccoliWisdomTimer
{
    private readonly ILogger<BroccoliWisdomTimer> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _apiUrl;

    public BroccoliWisdomTimer(
    ILogger<BroccoliWisdomTimer> logger,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();

        _apiUrl = configuration["WisdomApiUrl"]
            ?? "http://localhost:5054";
    }

    [Function(nameof(BroccoliWisdomTimer))]
    public async Task Run(
        [TimerTrigger("0 * * * * *")] TimerInfo timerInfo)
    {
        _logger.LogInformation(
            "Broccoli Wisdom Timer started at: {Time}",
            DateTime.UtcNow);

        try
        {
            var response = await _httpClient.PostAsync(
    $"{_apiUrl}/api/wisdom/next",
    null);

            response.EnsureSuccessStatusCode();

            var wisdom = await response.Content.ReadAsStringAsync();

            _logger.LogInformation(
                "New broccoli wisdom selected: {Wisdom}",
                wisdom);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve new broccoli wisdom.");
        }
    }
}