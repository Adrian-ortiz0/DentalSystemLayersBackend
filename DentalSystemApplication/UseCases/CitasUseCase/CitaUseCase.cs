using DentalSystemApplication.Dtos.Cita;
using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using DentalSystemDomain.Enums;
using Microsoft.AspNetCore.Identity;


namespace DentalSystemApplication.UseCases.CitasUseCase
{
    public class CitaUseCase
    {
        private readonly IRepositorio _repositorio;
        private readonly UserManager<IdentityUser> _userManager;

        public CitaUseCase(IRepositorio respoistorio, UserManager<IdentityUser> userManager)
        {
            _repositorio = respoistorio;
            _userManager = userManager;
        }
        public async Task<List<DentalSystemDomain.Entities.Cita>> GetAllCitaUseCase()
        {
            var pacientes = await _repositorio.CitaRepository.GetAllCitas();
            return pacientes;
        }
        public async Task<List<Cita>> GetAllCitasByOdontologoIdUseCase(int odontologoId)
        {
            var citas = await _repositorio.CitaRepository.GetCitasByOdontologoId(odontologoId);
            return citas;
        }
        public async Task<Cita> GetCitaByIdUseCase(int id)
        {
            var cita = await _repositorio.CitaRepository.GetCitaById(id);
            return cita;
        }
        public async Task<UpdateCitaDto> UpdateCitaUseCase(UpdateCitaDto dto, int userIdSesion)
        {
            var cita = await _repositorio.CitaRepository.GetCitaById(dto.Id);
            if (cita == null)
            {
                throw new Exception($"No se encontró una cita con el ID {dto.Id}");
            }
            cita.PacienteId = dto.PacienteId;
            cita.OdontologoId = userIdSesion;
            cita.FechaCita = dto.FechaCita;
            cita.Motivo = EnumGeneral.MotivoDefault;
            cita.FechaModifica = DateTime.UtcNow;
            cita.UserModificaId = userIdSesion;
            //cita.EstadoId = dto.EstadoId;

            await _repositorio.CitaRepository.UpdateCita(cita);
            return dto;
        }
        public async Task<int> CreateCitaUseCase(CreateCitaDto dto, int userIdSesion)
        {
            var cita = new Cita
            {
                OdontologoId = userIdSesion,
                PacienteId = dto.PacienteId,
                FechaCita = dto.FechaCita,
                Motivo = dto.Motivo,
                FechaCrea = DateTime.UtcNow,
                FechaModifica = DateTime.UtcNow,
                EstadoId = EnumGeneral.EstadoActivo,
                UserModificaId = userIdSesion,
            };

            var citaId = await _repositorio.CitaRepository.CreateCita(cita);
            return citaId;
        }
        public async Task<bool> DeleteCitaUseCase(int id)
        {
            var cita = await _repositorio.CitaRepository.GetCitaById(id);
            if (cita == null)
            {
                throw new Exception($"No se encontró una cita con el ID {id}");
            }
            await _repositorio.CitaRepository.DeleteCita(cita.Id);
            return true;
        }
    }
}
