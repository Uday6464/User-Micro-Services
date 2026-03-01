using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User_Micro_Services_Domain.Entity
{
    [Table("role")]
    public class role
    {
        public Guid? ID { get; set; }

        public string? roleName { get; set; }
    }
}
