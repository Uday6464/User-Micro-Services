using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.DTO;
using User_Services_Domin.Interface;
using Users_Servives_Infrastracture.DBContext;

namespace Users_Servives_Infrastracture.Repos
{
    internal class AuthenticationRepository : IAuthentication
    {
        private readonly UserDBContext _db;
        private readonly JwtServices _jwtServices;
        private readonly ILogger<AuthenticationRepository> _logger;

        public AuthenticationRepository(UserDBContext db,JwtServices jwtServices,ILogger<AuthenticationRepository> logger)
        {
            _db = db;
            _jwtServices = jwtServices;
            _logger = logger;
        }
        public async Task<JwtResponse> Login(LoginDTO loginDTO)
        {

            if (loginDTO.Email == string.Empty || loginDTO.Password == string.Empty)
                throw new  ArgumentException("Please provide credentails");

            var user = _db.users.Where(u => u.email == loginDTO.Email && u.passowrd ==loginDTO.Password).FirstOrDefault();
            if (user == null)
                throw new ArgumentException("Invalid credentails");

            //call JWt services to generate token
            var role = _db.roles.FirstOrDefault(o=>o.ID == user.roleId);
            
            var token = _jwtServices.GenerateToken(user.ID,user.email,role.roleName);
            var rToken = _jwtServices.GenerateRefreshToken();

            //create JWT response
             if (token == null || rToken == null)
                throw new ArgumentException("Error generating token");

            //store refresh token in database
            user.rToken = rToken;
            user.TknExpry = DateTime.UtcNow.AddDays(7);


             _db.users.Update(user);
            await _db.SaveChangesAsync();

            _logger.LogInformation("User {Email} logged in successfully", user.email);

            JwtResponse jwtResponse = new JwtResponse()
            {
                JwtToken = token,
                RToekn = rToken,
                TknExpry = DateTime.UtcNow.AddDays(7),
            };
            return jwtResponse;
        }

        public async Task<JwtResponse> RefreshToken(string rToken)
        {
            if (rToken == null)
                throw new ArgumentException("Please provide the valid Refresh token");

            var user =await _db.users.FirstOrDefaultAsync(u => u.rToken == rToken);
            if (user == null || user.TknExpry < DateTime.UtcNow)
                throw new ArgumentException("Invalid or expired refresh token");

            var role = await _db.roles.FirstOrDefaultAsync(o => o.ID == user.roleId);
            var token = _jwtServices.GenerateToken(user.ID, user.email, role.roleName);
            var newRToken = _jwtServices.GenerateRefreshToken();
            if (token == null || newRToken == null)
                throw new ArgumentException("Error generating token");

            user.rToken = newRToken;    
            user.TknExpry = DateTime.UtcNow.AddDays(7);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Refresh token for user {Email} generated successfully", user.email);

            return new JwtResponse()
            {
                JwtToken = token,
                RToekn = newRToken,
                TknExpry = DateTime.UtcNow.AddDays(7),
            };
        }

        public async Task<role> GetRole(Guid id)
        {
            var role = await _db.roles.FirstOrDefaultAsync(o => o.ID == id);
            if (role == null)
                throw new ArgumentException("Invalid user id");

            return role;
        }
    }
}
