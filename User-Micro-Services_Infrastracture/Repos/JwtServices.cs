using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Users_Servives_Infrastracture.Repos
{
    public class JwtServices
    {
        private readonly IConfiguration _ICON;
        public JwtServices(IConfiguration ICON) 
        {
           _ICON = ICON;
        }

        public string GenerateToken(Guid id,string email, string role)
        {
            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_ICON["Jwt:Key"])); 
            var creds=new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //claims
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            //genearete token
            var token = new JwtSecurityToken(
                    issuer: _ICON["Jwt:Issuer"],
                    audience: _ICON["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(int.Parse(_ICON["Jwt:AccessTokenExpirationMinutes"])),
                     signingCredentials: creds
                    
                        
                );
            Console.WriteLine(_ICON["Jwt:AccessTokenExpirationMinutes"]);
            var JWTOken = new JwtSecurityTokenHandler().WriteToken(token);

            return JWTOken;
        }

        //refresh token
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

     }
}
