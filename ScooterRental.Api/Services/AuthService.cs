using AutoMapper;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Exceptions;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Services
{
    public class AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IMapper mapper,
        TimeProvider timeProvider) : IAuthService
    {
        public async Task<UserResponseDto> RegisterAsync(RegisterDto dto)
        {
            var user = mapper.Map<User>(dto);
            if (await users.GetByEmailAsync(user.Email) != null)
                throw new BusinessRuleException("Користувач з таким email вже існує.");

            user.PasswordHash = passwordHasher.Hash(dto.Password);
            await users.CreateAsync(user);
            return mapper.Map<UserResponseDto>(user);
        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
            if (user == null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Неправильний email або пароль.");

            return await IssueTokensAsync(user);
        }

        public async Task<TokenResponseDto> RefreshAsync(RefreshTokenDto dto)
        {
            var user = await users.GetByRefreshTokenHashAsync(
                tokenService.HashRefreshToken(dto.RefreshToken));

            if (user == null || user.RefreshTokenExpiresAt <= timeProvider.GetUtcNow().UtcDateTime)
                throw new UnauthorizedAccessException("Refresh token недійсний або прострочений.");

            return await IssueTokensAsync(user);
        }

        // Новий refresh token замінює попередній, тому старий більше не діє.
        private async Task<TokenResponseDto> IssueTokensAsync(User user)
        {
            if (user.Status == UserStatus.Blocked)
                throw new ForbiddenException("Акаунт користувача заблоковано.");

            var access = tokenService.GenerateAccessToken(user);
            var refresh = tokenService.GenerateRefreshToken();

            user.RefreshTokenHash = tokenService.HashRefreshToken(refresh.Token);
            user.RefreshTokenExpiresAt = refresh.ExpiresAt;
            await users.UpdateAsync(user);

            return new TokenResponseDto
            {
                AccessToken = access.Token,
                RefreshToken = refresh.Token,
                AccessTokenExpiresAt = access.ExpiresAt
            };
        }
    }
}
