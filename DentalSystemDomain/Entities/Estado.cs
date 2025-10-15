using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Entities
{
    public class Estado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe indicar el Nombre")]
        [Display(Name = "Nombre")]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe indicar el Código")]
        [Display(Name = "Código")]
        [MaxLength(50)]
        public string Codigo { get; set; }
    }
}
