using DentalSystemApplication.Services.Repositories;
using DentalSystemInfraestructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemInfraestructure.Repositories
{
    public class Repositorio : IRepositorio
    {
        private readonly DatabaseContext _databaseContext;
        private ICitaRepository _citaRepository;
        private IPacienteRepository _pacienteRepository;
        private IOdontologoRepository _odontologoRepository;

        public Repositorio(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public IOdontologoRepository OdontologoRepository
        {
            get
            {
                _odontologoRepository ??= new OdontologoRepository(_databaseContext);
                return _odontologoRepository;
            }
        }
        public IPacienteRepository PacienteRepository
        {
            get
            {
                _pacienteRepository ??= new PacienteRepository(_databaseContext);
                return _pacienteRepository;
            }
        }
        public ICitaRepository CitaRepository
        {
            get
            {
                _citaRepository ??= new CitaRepository(_databaseContext);
                return _citaRepository;
            }
        }
    }
}
