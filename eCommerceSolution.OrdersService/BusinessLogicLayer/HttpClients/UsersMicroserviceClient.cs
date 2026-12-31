using eCommerce.OrdersMicroservice.BusinessLogicLayer.DTO;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net;
using System.Text.Json;

namespace eCommerce.OrdersMicroservice.BusinessLogicLayer.HttpClients;

public class UsersMicroserviceClient(HttpClient httpClient,
    ILogger<UsersMicroserviceClient> logger,
    IDistributedCache cache)
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<UsersMicroserviceClient> _logger = logger;
    private readonly IDistributedCache _cache = cache;

    public async Task<UserDTO?> GetUserByUserID(Guid userID)
    {
        try
        {
            string caheKey = $"user_{userID}";

            string? cachedUser = await _cache.GetStringAsync(caheKey);

            if (!string.IsNullOrEmpty(cachedUser))
            {
                return JsonSerializer.Deserialize<UserDTO>(cachedUser);
            }

            HttpResponseMessage response = await _httpClient.GetAsync($"/gateway/users/{userID}");

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    throw new HttpRequestException("Bad request", null, HttpStatusCode.BadRequest);
                }
                else
                {
                    return new UserDTO(Guid.Empty, "Temporarily unavailable", "Temporarily unavailable", "Temporarily unavailable");
                }
            }

            UserDTO? user = await response.Content.ReadFromJsonAsync<UserDTO>();

            if (user != null)
            {
                string serializedUser = JsonSerializer.Serialize(user);

                var options = new DistributedCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                    .SetSlidingExpiration(TimeSpan.FromMinutes(1));

                await _cache.SetStringAsync(caheKey, serializedUser, options);
            }

            return user ?? throw new ArgumentException("Invalid User ID");
        }
        catch (BrokenCircuitException ex)
        {
            _logger.LogInformation($"Circuit breaker is open. Returning fallback response for userID: {userID}. Exception: {ex.Message}");
            return new UserDTO(Guid.Empty, "Temporarily unavailable (Circuit Breaker)", "Temporarily unavailable (Circuit Breaker)", "Temporarily unavailable (Circuit Breaker)");
        }
        catch (TimeoutRejectedException ex)
        {
            _logger.LogInformation($"Request timed out for userID: {userID}. Exception: {ex.Message}");
            return new UserDTO(Guid.Empty, "Temporarily unavailable (Timeout)", "Temporarily unavailable (Timeout)", "Temporarily unavailable (Timeout)");
        }

    }
}

