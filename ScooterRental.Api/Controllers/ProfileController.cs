using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Controllers
{
    // Власний профіль доступний будь-якому авторизованому користувачу.
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ProfileController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<UserResponseDto>> Get() =>
            Ok(await userService.GetByIdAsync(User.GetUserId()));
    }
}
