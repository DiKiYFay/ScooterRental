using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/auth")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> Register(RegisterDto dto) =>
            StatusCode(StatusCodes.Status201Created, await authService.RegisterAsync(dto));

        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login(LoginDto dto) =>
            Ok(await authService.LoginAsync(dto));

        [HttpPost("refresh")]
        public async Task<ActionResult<TokenResponseDto>> Refresh(RefreshTokenDto dto) =>
            Ok(await authService.RefreshAsync(dto));
    }
}
