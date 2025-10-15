using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Dtos.Horario
{
    public class GetDiaConBloqueDto
    {
        public string Dia { get; set; }
        public List<GetHorariosDto> Bloques { get; set; }
    }
}
