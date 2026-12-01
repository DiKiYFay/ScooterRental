using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class ScooterController(IScooterService scooterService) : ControllerBase
    {
        [HttpGet("map")]
        [AllowAnonymous]
        public async Task<ActionResult<List<ScooterResponseDto>>> GetMap() =>
            Ok(await scooterService.GetMapAsync());

        [HttpGet]
        public async Task<ActionResult<List<ScooterResponseDto>>> GetAll() =>
            Ok(await scooterService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<ScooterResponseDto>> GetById(string id) =>
            Ok(await scooterService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<ScooterResponseDto>> Create(CreateScooterDto dto)
        {
            var scooter = await scooterService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = scooter.Id }, scooter);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateScooterDto dto)
        {
            await scooterService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await scooterService.DeleteAsync(id);
            return NoContent();
        }
    }
}
