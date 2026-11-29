using AgriOneInventorySystem.Application.Common.Interfaces;
using AgriOneInventorySystem.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Infrastructure.Auth
{
    public class AuthTokenService : IAuthTokenService
    {
        private readonly IConfiguration _configuration;

        public AuthTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateAuthToken(User? user)
        {
            var key = _configuration["AppSettings:Token"]!;
            var issuer = _configuration["AppSettings:Issuer"]!;
            var audience = _configuration["AppSettings:Audience"]!;

            return GenerateJwtToken(user, key, issuer, audience);

        }

        private static string GenerateJwtToken(User user, string key, string issuer, string audience)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyBytes = Encoding.UTF8.GetBytes(key);

            var tokenDesciptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(keyBytes),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDesciptor);
            return tokenHandler.WriteToken(token);
        }

        //PAG PINAG-SAMA
        //public string GenerateAuthToken(User? user)
        //{
        //    var key = _configuration["AppSettings:Token"]!;
        //    var issuer = _configuration["AppSettings:Issuer"]!;
        //    var audience = _configuration["AppSettings:Audience"]!;

        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var keyBytes = Encoding.UTF8.GetBytes(key);

        //    var tokenDesciptor = new SecurityTokenDescriptor
        //    {
        //        Subject = new ClaimsIdentity(new[]
        //        {
        //            new Claim(ClaimTypes.Name, user.Username),
        //            new Claim(ClaimTypes.Role, user.Role),
        //            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        //        }),
        //        Expires = DateTime.UtcNow.AddMinutes(3),
        //        Issuer = issuer,
        //        Audience = audience,
        //        SigningCredentials = new SigningCredentials(
        //            new SymmetricSecurityKey(keyBytes),
        //            SecurityAlgorithms.HmacSha256Signature)
        //    };

        //    var token = tokenHandler.CreateToken(tokenDesciptor);
        //    return tokenHandler.WriteToken(token);
        //}
    }
}
