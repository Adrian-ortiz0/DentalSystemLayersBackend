using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Dtos.Cita
{
    public class UpdateCitaDto
    {
        public int Id { get; set; }
        public int OdontologoId { get; set; }
        public int PacienteId { get; set; }
        public DateTime FechaCita { get; set; }
        public string? Motivo { get; set; } = "Consulta General";
        public int EstadoId { get; set; }
    }
}
