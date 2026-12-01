using System.Security.Claims;

namespace ScooterRental.Api.Controllers
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserId(this ClaimsPrincipal principal) =>
            principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Токен не містить ID користувача.");
    }
}
