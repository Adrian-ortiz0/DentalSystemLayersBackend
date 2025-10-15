using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Exceptions
{
    public class BussinessException : Exception
    {
        public BussinessException(string message) : base(message)
        {

        }

        public string ErrorCode { get; set; } = "0X004";
    }
}
