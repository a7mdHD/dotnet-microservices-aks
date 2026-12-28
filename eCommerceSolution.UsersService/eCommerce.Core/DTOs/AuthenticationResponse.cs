namespace eCommerce.Core.DTOs;

public record AuthenticationResponse(
    Guid Id,
    string Email,
    string Name,
    string Gender,
    string Token,
    bool Success
)
{
    public AuthenticationResponse() : this(Guid.Empty, string.Empty, string.Empty, string.Empty, string.Empty, false) { }
}
