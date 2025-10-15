using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Dtos.Odontologo
{
    public class GetOdontologoStatsDto
    {
        public int CitasHoy { get; set; }
        public int TotalPacientes { get; set; }
        public int TotalCitasPendientes { get; set; }
        public int TotalOdontologos { get; set; }
    }
}
