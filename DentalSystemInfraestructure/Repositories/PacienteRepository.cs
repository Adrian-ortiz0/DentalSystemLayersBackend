using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using DentalSystemDomain.Enums;
using DentalSystemDomain.Exceptions;
using DentalSystemInfraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalSystemInfraestructure.Repositories
{
    public class PacienteRepository : GenericRepository<Paciente>, IPacienteRepository
    {
        private readonly DatabaseContext _databaseContext;
        public PacienteRepository(DatabaseContext databaseContext) : base(databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public async Task<int> CreatePaciente(Paciente paciente)
        {
            await base.AddAsync(paciente);
            return paciente.Id;
        }
        public async Task DeletePaciente(int id)
        {
            var paciente = await _databaseContext.Pacientes.FindAsync(id);
            if (paciente == null)
                throw new RecordNotFoundException($"Paciente con id {id} no encontrado.");
            paciente.EstadoId = EnumGeneral.EstadoInactivo;
            await _databaseContext.SaveChangesAsync();
        }
        public async Task<List<Paciente>> GetAllPacientes()
        {
            return await _databaseContext.Pacientes.Where(c => c.EstadoId == EnumGeneral.EstadoActivo).Include(c => c.TipoDocumento).Include(c => c.Estado).ToListAsync();
        }
        public async Task<Paciente> GetPacienteById(int id)
        {
            var paciente = await _databaseContext.Pacientes.FindAsync(id);
            if (paciente == null)
            {
                throw new RecordNotFoundException($"Paciente con id {id} no encontrado.");
            }

            return paciente;
        }
        public Task<List<Paciente>> GetPacientesByOdontologoId(int odontologoId)
        {
            var pacientes = _databaseContext.Pacientes.Where(c => c.OdontologoId == odontologoId && c.EstadoId == EnumGeneral.EstadoActivo).Include(c => c.TipoDocumento);
            return pacientes.ToListAsync();
        }
        public async Task UpdatePaciente(Paciente paciente)
        {
            _databaseContext.Pacientes.Update(paciente);
            await _databaseContext.SaveChangesAsync();
        }
    }
}
