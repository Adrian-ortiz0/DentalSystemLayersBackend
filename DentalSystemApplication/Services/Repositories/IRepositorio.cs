using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Services.Repositories
{
    public interface IRepositorio
    {
        /// <summary>
        /// Gestiona Las citas
        /// </summary>
        public ICitaRepository CitaRepository { get; }
        /// <summary>
        /// Gestiona Los Pacientes
        /// </summary>
        public IPacienteRepository PacienteRepository { get; }
        /// <summary>
        /// Gestiona Los Odontologos
        /// </summary>
        public IOdontologoRepository OdontologoRepository { get; }

    }
}
