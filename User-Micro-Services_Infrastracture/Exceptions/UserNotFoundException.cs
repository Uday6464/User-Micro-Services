using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users_Servives_Infrastracture.Exceptions
{
    public class UserNotFoundException : InfraException
    {
        public UserNotFoundException(Guid id) : base("User is not found") { }
    }
}
