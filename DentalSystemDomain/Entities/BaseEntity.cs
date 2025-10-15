using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime FechaCrea { get; set; }
        public DateTime FechaModifica { get; set; }
        public Odontologo? UserModifica { get; set; }
        public int? UserModificaId { get; set; }
        public Estado Estado { get; set; }
        public int EstadoId { get; set; }

    }
}
