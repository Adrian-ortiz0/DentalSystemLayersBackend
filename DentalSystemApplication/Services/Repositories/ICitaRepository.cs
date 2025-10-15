using DentalSystemDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Services.Repositories
{
    public interface ICitaRepository
    {
        Task<int> CreateCita(Cita cita);
        Task UpdateCita(Cita cita);
        Task DeleteCita(int id);
        Task<List<Cita>> GetAllCitas();
        Task<Cita> GetCitaById(int id);
        Task<List<Cita>> GetCitasByPacienteId(int pacienteId);
        Task<List<Cita>> GetCitasByOdontologoId(int odontologoId);
        Task<List<Cita>> GetCitasDelDiaByOdontologoId(int odontologoId);
        Task<List<Cita>> GetCitasPendientesByOdontologoId(int odontologoId);
    }
}
