using ExpenseTracker.Domain.Constracts;
using ExpenseTracker.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Services.UserService
{
    public class TokenService : ITokenService
    {
        private readonly SymmetricSecurityKey _symmetricsecuritykey;
        private readonly string? _ValidIssuer;
        private readonly string? _ValidAudience;
        private readonly double _expiry;
      
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<TokenService> _logger;
        public TokenService (IConfiguration configuration,UserManager<ApplicationUser> userManager,ILogger<TokenService> logger)
        {
            var jwtSettings = configuration.GetSection ( "JwtSettings").Get<JwtSettings>();
            if(jwtSettings == null || string.IsNullOrEmpty(jwtSettings.Key))
            {
                throw new ArgumentNullException(nameof(jwtSettings), "JWT settings are not configured properly.");
            }
            _symmetricsecuritykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));
            _ValidIssuer = jwtSettings.ValidIssuer;
            _ValidAudience = jwtSettings.ValidAudience;
            _expiry = jwtSettings.Expiry;
            _logger = logger;
            _userManager = userManager;

        }
        public async Task<string> GenerateTokenAsync (ApplicationUser user)
        {
            var signingCredentials = new SigningCredentials(_symmetricsecuritykey,SecurityAlgorithms.HmacSha256);
            var claims = await GetClaims(user);
            var token = CreateJwtSecurityToken(claims, signingCredentials);
            return new JwtSecurityTokenHandler().WriteToken(token);


        }
        private async Task<List<Claim>> GetClaims (ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim (ClaimTypes.Name,user.FullName?? string.Empty),
                new Claim (ClaimTypes.NameIdentifier, user.Id ?? string.Empty),
                new Claim(ClaimTypes.Email,user.Email ?? string.Empty),
                new Claim("FirstName",user.FirstName ?? string.Empty),
                new Claim("LastName",user.LastName ?? string.Empty),
                

            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            return claims;
        }
        private JwtSecurityToken CreateJwtSecurityToken(List<Claim> claims, SigningCredentials signingCredentials)
        {
            return new JwtSecurityToken(
                issuer: _ValidIssuer,
                audience: _ValidAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_expiry),
                signingCredentials: signingCredentials
                );
        }

        public string GenerateRefreshToken()
        {
            var randonNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randonNumber);
            return Convert.ToBase64String(randonNumber);
        }
    }
}
