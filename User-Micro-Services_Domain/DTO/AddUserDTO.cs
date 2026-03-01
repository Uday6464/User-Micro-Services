using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User_Services_Domin.DTO
{
    public class AddUserDTO
    {
        public string? name { get; set; }
        public string? email { get; set; }
        public string? phone { get; set; }
        public string? passowrd { get; set; }

        public Guid? roleId { get; set; }
    }
}
