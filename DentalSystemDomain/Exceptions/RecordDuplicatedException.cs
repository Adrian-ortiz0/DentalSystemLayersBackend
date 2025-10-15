using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Exceptions
{
    public class RecordDuplicatedException : Exception
    {
        public RecordDuplicatedException(string message) : base(message)
        {

        }

        public string ErrorCode { get; set; } = "0X003";
    }
}
