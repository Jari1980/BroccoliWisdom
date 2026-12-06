using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Broccoli.Functions.Functions;

public class BroccoliWisdomTimer
{
    private readonly ILogger<BroccoliWisdomTimer> _logger;
    private readonly HttpClient _httpClient;

    public BroccoliWisdomTimer(
        ILogger<BroccoliWisdomTimer> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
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
                "http://localhost:5054/api/wisdom/next",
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