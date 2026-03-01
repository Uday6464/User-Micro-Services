using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using User_Services_Domin.DTO;
using User_Services_Domin.Interface;

namespace Users_Micro_Services.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthentication _auth;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAuthentication auth, ILogger<AuthController> logger)
        {
            _auth = auth;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO log)
        {
            if(log.Email ==string.Empty || log.Password ==string.Empty) 
                return BadRequest("Please provide credentails to log in");

            var result = await _auth.Login(log);

            if(result == null) return BadRequest("Invalid credentials");    
            return Ok(result);
        }

        [HttpPost]
        [Route("refresh")]
        public async Task<IActionResult> RefreshToken(JwtResponse rToken)
        {
            if (rToken.RToekn == string.Empty)
                return BadRequest("Please provide refresh token");

            var result = await _auth.RefreshToken(rToken.RToekn);
            if (result == null) return BadRequest("Invalid refresh token");
            return Ok(result);
        }
        //[HttpGet("{id}")]
        //public async Task<IActionResult> getroles(Guid id)
        //{
        //    var result = await _auth.GetRole(id);
        //    return Ok(result);
        //}
    }
}
