using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Entities
{
    public class Cita : BaseEntity
    {
        public Odontologo Odontologo { get; set; }
        public int OdontologoId { get; set; }
        public Paciente Paciente { get; set; }
        public int PacienteId { get; set; }
        public string? Motivo { get; set; }
        public DateTime FechaCita { get; set; }
    }
}
