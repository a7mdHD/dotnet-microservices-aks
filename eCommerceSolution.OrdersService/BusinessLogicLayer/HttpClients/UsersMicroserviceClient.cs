using eCommerce.OrdersMicroservice.BusinessLogicLayer.DTO;
using Microsoft.Extensions.Logging;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net;

namespace eCommerce.OrdersMicroservice.BusinessLogicLayer.HttpClients;

public class UsersMicroserviceClient(HttpClient httpClient, ILogger<UsersMicroserviceClient> logger)
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<UsersMicroserviceClient> _logger = logger;

    public async Task<UserDTO?> GetUserByUserID(Guid userID)
    {
        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/users/{userID}");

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

