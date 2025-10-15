using System.ComponentModel.DataAnnotations;

namespace DentalSystemDomain.Entities
{
    public class Odontologo : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(100)]
        public string Apellido { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }
        public TipoDocumento TipoDocumento { get; set; }
        public int TipoDocumentoId { get; set; }

        [Required]
        [MaxLength(20)]
        public string NumeroDocumento { get; set; }

        public DateTime FechaNacimiento { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? Especialidad { get; set; }
    }
}
