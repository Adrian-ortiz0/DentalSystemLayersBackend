using DentalSystemDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Services.Repositories
{
    public interface IPacienteRepository
    {
        Task<int> CreatePaciente(Paciente paciente);
        Task UpdatePaciente(Paciente paciente);
        Task DeletePaciente(int id);
        Task<List<Paciente>> GetAllPacientes();
        Task<Paciente> GetPacienteById(int id);
        Task<List<Paciente>> GetPacientesByOdontologoId(int odontologoId);

    }
}
