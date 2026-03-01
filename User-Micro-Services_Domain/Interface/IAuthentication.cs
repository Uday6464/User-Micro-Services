using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.DTO;



namespace User_Services_Domin.Interface
{
    public interface IAuthentication
    {
        Task<JwtResponse> Login(LoginDTO loginDTO);
         Task<JwtResponse> RefreshToken(string rToken);

       Task<role> GetRole(Guid id);
    }
}
