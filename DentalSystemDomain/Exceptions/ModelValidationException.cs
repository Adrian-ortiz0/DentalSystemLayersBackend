using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Exceptions
{
    public class ModelValidationException : Exception
    {
        public DetailModelValidationException Detail { get; set; }
    }

    public class DetailModelValidationException
    {
        public string Title { get; set; }

        public string ErrorCode { get; set; } = "0X002";

        public List<ErrorValidationDetail> Errors { get; set; }
    }

    public class ErrorValidationDetail
    {
        public string FieldName { get; set; }

        public List<string> ErrorsDescription { get; set; }
    }
}
