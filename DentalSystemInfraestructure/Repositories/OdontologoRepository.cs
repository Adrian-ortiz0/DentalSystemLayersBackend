using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using DentalSystemDomain.Enums;
using DentalSystemDomain.Exceptions;
using DentalSystemInfraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalSystemInfraestructure.Repositories
{
    public class OdontologoRepository : GenericRepository<Odontologo>, IOdontologoRepository
    {
        private readonly DatabaseContext _databaseContext;

        public OdontologoRepository(DatabaseContext databaseContext) : base(databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public async Task<int> CreateOdontologo(Odontologo odontologo)
        {
            await base.AddAsync(odontologo);
            return odontologo.Id;
        }

        public async Task DeleteOdontologo(int id)
        {
            var odontologo = await _databaseContext.Odontologos.FindAsync(id);
            if (odontologo == null)
                throw new RecordNotFoundException($"Odontologo con id {id} no encontrado.");
            odontologo.EstadoId = EnumGeneral.EstadoInactivo;
            await _databaseContext.SaveChangesAsync();
        }

        public async Task<List<Odontologo>> GetAllOdontologos()
        {
            return await _databaseContext.Odontologos.Where(c => c.EstadoId == EnumGeneral.EstadoActivo).Include(c => c.TipoDocumento).Include(c => c.Estado).ToListAsync();
        }

        public async Task<Odontologo> GetOdontologoById(int id)
        {
            var odontologo = await _databaseContext.Odontologos.FindAsync(id);
            if (odontologo == null)
                throw new RecordNotFoundException($"Odontologo con id {id} no encontrado.");

            return odontologo;
        }

        public async Task<Odontologo> GetUserByIdentificacion(string numeroDocumento)
        {
            return await base.GetBySpecAsync<Odontologo>(s => s.NumeroDocumento == numeroDocumento);
        }

        public async Task<Odontologo> GetUserByUsername(string username)
        {
            Odontologo odontologo = await base.GetBySpecAsync<Odontologo>(s => s.Username == username);

            return odontologo is null ? throw new RecordNotFoundException($"Odontologo con username {username} no encontrado.") : odontologo;
        }

        public async Task UpdateOdontologo(Odontologo odontologo)
        {
            _databaseContext.Odontologos.Update(odontologo);
            await _databaseContext.SaveChangesAsync();
        }
    }
}
