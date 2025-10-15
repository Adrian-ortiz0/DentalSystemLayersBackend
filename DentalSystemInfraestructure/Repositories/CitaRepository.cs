using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using DentalSystemDomain.Enums;
using DentalSystemDomain.Exceptions;
using DentalSystemInfraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemInfraestructure.Repositories
{
    public class CitaRepository : GenericRepository<Cita>, ICitaRepository
    {
        private readonly DatabaseContext _databaseContext;

        public CitaRepository(DatabaseContext databaseContext) : base(databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public async Task<int> CreateCita(Cita cita)
        {
            var result = await base.AddAsync(cita);
            return result.Id;
        }

        public async Task DeleteCita(int id)
        {
            var cita = await _databaseContext.Citas.FindAsync(id);
            if (cita == null)
                throw new RecordNotFoundException($"Cita con id {id} no encontrado.");
            cita.EstadoId = EnumGeneral.EstadoInactivo;
            await _databaseContext.SaveChangesAsync();
        }

        public async Task<List<Cita>> GetAllCitas()
        {
            var citas = _databaseContext.Citas.Where(c => c.EstadoId == EnumGeneral.EstadoActivo).Include(c => c.Paciente).Include(c => c.Odontologo);
            return await citas.ToListAsync();
        }

        public async Task<Cita> GetCitaById(int id)
        {
            var cita = _databaseContext.Citas.FindAsync(id);
            if (cita == null)
                throw new RecordNotFoundException($"Cita con id {id} no encontrado.");
            return await cita;
        }

        public async Task<List<Cita>> GetCitasDelDiaByOdontologoId(int odontologoId)
        {
            DateTime hoy = DateTime.UtcNow.Date;
            DateTime manana = hoy.AddDays(1);

            var citasList = await _databaseContext.Citas
                .Where(c => c.OdontologoId == odontologoId && c.FechaCita >= hoy && c.FechaCita < manana && c.EstadoId == EnumGeneral.EstadoActivo)
                .Include(c => c.Paciente).Include(c => c.Odontologo).ToListAsync();

            return citasList;
        }

        public async Task<List<Cita>> GetCitasByPacienteId(int pacienteId)
        {
            var citasPaciente = _databaseContext.Citas.Where(c => c.PacienteId == pacienteId && c.EstadoId == EnumGeneral.EstadoActivo).Include(c => c.Paciente).Include(c => c.Odontologo);
            return await citasPaciente.ToListAsync();
        }

        public async Task UpdateCita(Cita cita)
        {
            _databaseContext.Citas.Update(cita);
            await _databaseContext.SaveChangesAsync();
        }

        public async Task<List<Cita>> GetCitasPendientesByOdontologoId(int odontologoId)
        {
            var citasList = await _databaseContext.Citas
                .Where(c => c.OdontologoId == odontologoId && c.EstadoId == EnumGeneral.EstadoPendiente)
                .Include(c => c.Paciente).Include(c => c.Odontologo).ToListAsync();

            return citasList;
        }

        public async Task<List<Cita>> GetCitasByOdontologoId(int odontologoId)
        {
            var citasList = await _databaseContext.Citas
                .Where(c => c.OdontologoId == odontologoId && c.EstadoId == EnumGeneral.EstadoActivo)
                .Include(c => c.Paciente).Include(c => c.Odontologo).Include(c => c.Estado).ToListAsync();
            return citasList;
        }
    }
}
