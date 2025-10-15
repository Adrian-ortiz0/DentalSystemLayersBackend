using DentalSystemDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Exceptions
{
    public class ResourceNotAllowedException : Exception
    {
        public ResourceNotAllowedException(string message, ActionEnum action) : base(message)
        {

        }

        public string ErrorCode { get; set; } = "0X004";
    }
}
