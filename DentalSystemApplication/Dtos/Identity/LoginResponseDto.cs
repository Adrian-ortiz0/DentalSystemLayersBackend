using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Dtos.Identity
{
    public class LoginResponseDto
    {
        public bool Success { get; set; }
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public string ErrorMessage { get; set; }
        public int OdontologoId { get; set; }
        public string NombreCompleto { get; set; }
        public string Especialidad { get; set; }
    }
}
