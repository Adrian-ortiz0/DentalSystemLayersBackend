using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Dtos.Horario
{
    public class GetHorariosDto
    {
        public int Id { get; set; }
        public DateTime FechaCita { get; set; }
        public string DiaCita { get; set; }
        public string HoraCita { get; set; }
        public string EstadoCita { get; set; }
        public int EstadoCitaId { get; set; }
        public string PacienteNombre { get; set; }
    }
}
