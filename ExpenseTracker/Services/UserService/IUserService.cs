using ExpenseTracker.Domain.Constracts;

namespace ExpenseTracker.Services.UserService
{
    public interface IUserService
    {
        Task <UserRegisterResponseDto> RegisterUserAsync(UserRegisterDto userRegisterDto);
        Task <UserResponseDto> LoginUserAsync(UserLoginDto userLoginDto);
        Task<UserResponseDto> GetUserById(Guid id);
        Task<CurrentUserResponseDto> GetCurrentUserAsync();
        Task <bool> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto);
        Task <bool> DeleteUserAsync(Guid id);
        Task <CurrentUserResponseDto> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto);
        Task <RevokeRefreshTokenResponse> RevokeRefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto);
    }
}
