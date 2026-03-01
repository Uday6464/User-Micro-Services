using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users_Servives_Infrastracture.Exceptions
{
    public class InfraException : Exception
    {
        public InfraException(string msg):base(msg) { }
    }
}
