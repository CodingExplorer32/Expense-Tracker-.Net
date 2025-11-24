using AutoMapper;
using ExpenseTracker.Domain.Constracts;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ExpenseTracker.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;
        private readonly ICurrentUser _currentUser;

        public UserService(
            UserManager<ApplicationUser> userManager,
            ICurrentUser currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<UserService> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
            _currentUser = currentUser;
        }

        public async Task<UserRegisterResponseDto> RegisterUserAsync(UserRegisterDto userRegisterDto)
        {
            _logger.LogInformation("Registering user with email: {Email}", userRegisterDto.Email);

            var existingUser = await _userManager.FindByEmailAsync(userRegisterDto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists.");

            var newUser = _mapper.Map<ApplicationUser>(userRegisterDto);
            newUser.UserName = await GenerateUsername(userRegisterDto.FirstName, userRegisterDto.LastName);

            var result = await _userManager.CreateAsync(newUser, userRegisterDto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(",", result.Errors.Select(e => e.Description));
                _logger.LogError("User creation failed: {Errors}", errors);
                throw new InvalidOperationException(errors);
            }

            return new UserRegisterResponseDto { Message = "User registered successfully." };
        }

        private async Task<string> GenerateUsername(string firstName, string lastName)
        {
            var username = $"{firstName.ToLower()}.{lastName.ToLower()}";
            var baseUsername = username;
            var count = 1;

            while (await _userManager.FindByNameAsync(username) != null)
            {
                username = baseUsername + count;
                count++;
            }

            return username;
        }

        public async Task<UserResponseDto> LoginUserAsync(UserLoginDto userLoginDto)
        {
            if (string.IsNullOrEmpty(userLoginDto.Email) || string.IsNullOrEmpty(userLoginDto.Password))
                throw new ArgumentException("Email and Password are required.");

            var user = await _userManager.FindByEmailAsync(userLoginDto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, userLoginDto.Password))
                throw new InvalidOperationException("User or Password Incorrect");

            var accessToken = await _tokenService.GenerateTokenAsync(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            using var sha256 = SHA256.Create();
            var hashToken = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(refreshToken));
            user.RefreshToken = Convert.ToBase64String(hashToken);
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            user.UpdatedAt = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            var response = _mapper.Map<UserResponseDto>(user);
            response.AccessToken = accessToken;
            response.RefreshToken = refreshToken;

            return response;
        }

        public async Task<UserResponseDto> GetUserById(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                throw new InvalidOperationException("User not found");

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<CurrentUserResponseDto> GetCurrentUserAsync()
        {
            var userId = _currentUser.GetUserId();
            if (string.IsNullOrEmpty(userId))
                throw new InvalidOperationException("User not found");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            return _mapper.Map<CurrentUserResponseDto>(user);
        }

        public async Task<CurrentUserResponseDto> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            using var sha256 = SHA256.Create();
            var hashToken = Convert.ToBase64String(sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(refreshTokenRequestDto.RefreshToken)));

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == hashToken);
            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new InvalidOperationException("Invalid or expired refresh token");

            var newAccessToken = await _tokenService.GenerateTokenAsync(user);

            var response = _mapper.Map<CurrentUserResponseDto>(user);
            response.AccessToken = newAccessToken;
            return response;
        }

        public async Task<RevokeRefreshTokenResponse> RevokeRefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            using var sha256 = SHA256.Create();
            var hashToken = Convert.ToBase64String(sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(refreshTokenRequestDto.RefreshToken)));

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == hashToken);
            if (user == null)
                throw new InvalidOperationException("Invalid refresh token");
            if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new InvalidOperationException("Refresh token already expired");

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userManager.UpdateAsync(user);

            return new RevokeRefreshTokenResponse { Message = "Refresh token revoked successfully" };
        }

        public async Task<bool> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                throw new InvalidOperationException("User not found");

            user.FirstName = updateUserDto.FirstName ?? string.Empty;
            user.LastName = updateUserDto.LastName ?? string.Empty;
            user.FullName = $"{updateUserDto.FirstName} {updateUserDto.LastName}";
            user.DateofBirth = updateUserDto.DateofBirth;
            user.UpdatedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                throw new InvalidOperationException("User not found");

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
    }
}
