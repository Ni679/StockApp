using Microsoft.AspNetCore.Identity; // Required for UserManager
using Microsoft.IdentityModel.Tokens;
using StockApp.Interfaces;
using StockApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StockApp.Service
{
    // TokenService is responsible for creating JWT tokens
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;
        private readonly UserManager<AppUser> _userManager; // 1. Inject UserManager

        // Constructor that receives configuration AND UserManager via dependency injection
        public TokenService(IConfiguration config, UserManager<AppUser> userManager)
        {
            _config = config;
            _userManager = userManager; // 2. Store the reference
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:SigningKey"]));
        }

        // Creates and returns a JWT token for the given user
        // Note: We change this to 'async' because fetching roles is an async operation
        public async Task<string> CreateToken(AppUser user)
        {
            // A. Base Claims (Email, Username)
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.GivenName, user.UserName)
            };

            // B. --- THE MISSING PART: Add Role Claims ---
            // This fetches "Admin", "User", etc. from the database
            var roles = await _userManager.GetRolesAsync(user);

            foreach (var role in roles)
            {
                // This adds the "role": "Admin" line to the token payload
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            // ---------------------------------------------

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds,
                Issuer = _config["JWT:Issuer"],
                Audience = _config["JWT:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}