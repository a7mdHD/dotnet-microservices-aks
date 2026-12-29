using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServicesContracts;

namespace eCommerce.Core.Services;

internal class UsersService(IUsersRepository usersRepository, IMapper mapper) : IUsersService
{
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<AuthenticationResponse?> LoginUserAsync(LoginRequest request)
    {
        var user = await _usersRepository.GetUserByEmailAsync(request.Email, request.Password);

        return user != null ? 
               _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "Token" } :
               null;
    }

    public async Task<AuthenticationResponse?> RegisterUserAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            Email = request.Email,
            Password = request.Password,
            PersonName = request.Name,
            Gender = request.Gender.ToString()
        };

        ApplicationUser? addedUser = await _usersRepository.AddUserAsync(user);

        return addedUser != null ?
            _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "Token" } :
            null;
    }

    public async Task<UserDTO> GetUserByUserID(Guid userID)
    {
        ApplicationUser? user = await _usersRepository.GetUserByUserID(userID);
        return _mapper.Map<UserDTO>(user);
    }
}
