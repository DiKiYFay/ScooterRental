using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class RentalController(IRentalService rentalService) : ControllerBase
    {
        private bool IsAdmin => User.IsInRole("Admin");

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<RentalResponseDto>>> GetAll() =>
            Ok(await rentalService.GetAllAsync());

        [HttpGet("my")]
        public async Task<ActionResult<List<RentalResponseDto>>> GetMy() =>
            Ok(await rentalService.GetByUserAsync(User.GetUserId()));

        [HttpGet("statistics")]
        public async Task<ActionResult<UserStatisticsDto>> GetStatistics() =>
            Ok(await rentalService.GetUserStatisticsAsync(User.GetUserId()));

        [HttpGet("revenue")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RevenueDto>> GetRevenue(DateTime from, DateTime to) =>
            Ok(await rentalService.GetRevenueAsync(from.ToUniversalTime(), to.ToUniversalTime()));

        [HttpGet("{id}")]
        public async Task<ActionResult<RentalResponseDto>> GetById(string id) =>
            Ok(await rentalService.GetByIdAsync(id, User.GetUserId(), IsAdmin));

        [HttpPost("start")]
        public async Task<ActionResult<RentalResponseDto>> Start(StartRentalDto dto)
        {
            var rental = await rentalService.StartRentalAsync(User.GetUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = rental.Id }, rental);
        }

        [HttpPost("{id}/finish")]
        public async Task<ActionResult<RentalResponseDto>> Finish(string id) =>
            Ok(await rentalService.FinishRentalAsync(id, User.GetUserId(), IsAdmin));

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<RentalResponseDto>> Cancel(string id, CancelRentalDto dto) =>
            Ok(await rentalService.CancelRentalAsync(id, User.GetUserId(), IsAdmin, dto));

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(string id, UpdateRentalDto dto)
        {
            await rentalService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            await rentalService.DeleteAsync(id);
            return NoContent();
        }
    }
}
