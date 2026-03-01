using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User_Micro_Services_Domain.Entity
{
    public class Users
    {
        public Guid ID { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public string? phone { get; set; }
        public string? passowrd { get; set; }
        public DateTime? cDate { get; set; }
        public DateTime? uDate { get; set; }
        public Guid? roleId { get; set; }

        public string? rToken { get; set; }
        public DateTime? TknExpry { get; set; }

        // public virtual Role? Role { get; set; }

    }
}
