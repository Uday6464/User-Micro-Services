using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User_Services_Domin.DTO
{
    public class JwtResponse
    {
        public string? JwtToken { get; set; }

        public string? RToekn { get; set; }

        public DateTime? TknExpry { get; set; }

        public Guid? UID { get; set; }
    }
}
