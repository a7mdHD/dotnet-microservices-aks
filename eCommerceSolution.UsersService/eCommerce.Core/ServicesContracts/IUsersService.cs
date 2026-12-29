using eCommerce.Core.DTO;
using eCommerce.Core.DTOs;

namespace eCommerce.Core.ServicesContracts;

public interface IUsersService
{
    Task<AuthenticationResponse?> RegisterUserAsync(RegisterRequest request);
    Task<AuthenticationResponse?> LoginUserAsync(LoginRequest request);
    Task<UserDTO> GetUserByUserID(Guid userID);

}
