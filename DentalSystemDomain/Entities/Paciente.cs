using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Entities
{
    public class Paciente : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(100)]
        public string Apellido { get; set; }
        public TipoDocumento TipoDocumento { get; set; }
        public int TipoDocumentoId { get; set; }

        [Required]
        [MaxLength(20)]
        public string NumeroDocumento { get; set; }

        public DateTime FechaNacimiento { get; set; }

        [Required]
        [MaxLength(20)]
        public string Telefono { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }
        public Odontologo odontologo { get; set; }
        public int OdontologoId { get; set; }

    }
}
