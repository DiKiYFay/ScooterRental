using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<UserResponseDto>>> GetAll() =>
            Ok(await userService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetById(string id) =>
            Ok(await userService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> Create(CreateUserDto dto)
        {
            var user = await userService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateUserDto dto)
        {
            await userService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await userService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/top-up")]
        public async Task<ActionResult<UserResponseDto>> TopUp(string id, TopUpDto dto) =>
            Ok(await userService.TopUpAsync(id, dto.Amount));
    }
}
