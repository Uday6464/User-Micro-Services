using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.DTO;
using User_Services_Domin.Interface;
using Users_Servives_Infrastracture.Exceptions;

namespace Users_Micro_Services.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUser _user;
        private readonly ILogger<UsersController> _logger;
        public UsersController(IUser user,ILogger<UsersController> logger)
        {
            _user = user;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var res = await _user.GetUsersAsync();
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(AddUserDTO usr)
        {
            try
            {
                var res = await _user.AddUser(usr);
                _logger.LogInformation("User added successfully with id: {Email}", res.email);
                 return Ok(res);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
           return BadRequest("Failed to add user");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var res = await _user.GetUserByIdAsync(id);
           // if(res == null)
               // return BadRequest("User is not found with "+ id);
            return Ok(res);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var res = await _user.DeleteUser(id);
            return Ok(res);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, Users usr)
        {
            var res = await _user.updateUser(id, usr);
            return Ok(res);
        }
    }
}
