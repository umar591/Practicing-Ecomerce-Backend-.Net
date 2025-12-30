
using Ecomerce.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ecomerce.Helper
{
    public class JWTGenerate
    {
        private readonly IConfiguration _config;
        public JWTGenerate(IConfiguration config)
        {
            _config = config ?? throw new ArgumentNullException("Configuration is missing");
        }

        public string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.UserRole.ToString())

            };
            var secretKey = _config["JWT:Key"] ?? throw new ArgumentNullException("JWT:Key is missing in configuration");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _config["JWT:issuer"] ?? throw new ArgumentNullException("JWT:Issuer is missing"),
                audience: _config["JWT:audience"] ?? throw new ArgumentNullException("JWT:audience is missing"),
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_config["JWT:time"] ?? throw new ArgumentNullException("JWT:Time is missing"))),
                claims: claims,
                signingCredentials: cred
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}