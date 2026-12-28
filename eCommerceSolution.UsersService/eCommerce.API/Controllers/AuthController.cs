using eCommerce.Core.DTOs;
using eCommerce.Core.ServicesContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUsersService usersService) : ControllerBase
{
    private readonly IUsersService _usersService = usersService;

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUserAsync([FromBody] RegisterRequest request)
    {
        if (request == null)
        {
            return BadRequest("Invalid registration data");
        }

        AuthenticationResponse? result = await _usersService.RegisterUserAsync(request);

        if (result == null || !result.Success)
        {
            return BadRequest();
        }

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUserAsync([FromBody] LoginRequest request)
    {
        if (request == null)
        {
            return BadRequest("Invalid login data");
        }

        AuthenticationResponse? result = await _usersService.LoginUserAsync(request);
        
        if (result == null || !result.Success)
        {
            return Unauthorized();
        }

        return Ok(result);
    }
}
