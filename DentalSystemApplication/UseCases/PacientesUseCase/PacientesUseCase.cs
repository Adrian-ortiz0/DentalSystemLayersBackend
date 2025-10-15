using DentalSystemApplication.Dtos.Odontologo;
using DentalSystemApplication.Dtos.Paciente;
using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using DentalSystemDomain.Enums;
using DentalSystemDomain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace DentalSystemApplication.UseCases.PacientesUseCase
{
    public class PacientesUseCase
    {
        private readonly IRepositorio _repositorio;
        private readonly UserManager<IdentityUser> _userManager;

        public PacientesUseCase(IRepositorio respoistorio, UserManager<IdentityUser> userManager)
        {
            _repositorio = respoistorio;
            _userManager = userManager;
        }
        public async Task<List<DentalSystemDomain.Entities.Paciente>> GetAllPacientesUseCase()
        {
            var pacientes = await _repositorio.PacienteRepository.GetAllPacientes();
            return pacientes;
        }
        public async Task<List<DentalSystemDomain.Entities.Paciente>> GetPacientesByOdontologoIdUseCase(int odontologoId)
        {
            var pacientes = await _repositorio.PacienteRepository.GetPacientesByOdontologoId(odontologoId);
            return pacientes;
        }
        public async Task<Paciente> GetPacienteByIdUseCase(int id)
        {
            var paciente = await _repositorio.PacienteRepository.GetPacienteById(id);
            return paciente;
        }
        public async Task<UpdatePacienteDto> UpdatePacienteUseCase(UpdatePacienteDto dto, int userIdSesion)
        {
            var paciente = await _repositorio.PacienteRepository.GetPacienteById(dto.Id);
            if (paciente == null)
            {
                throw new Exception($"No se encontró un paciente con el ID {dto.Id}");
            }
            paciente.Nombre = dto.Nombre;
            paciente.Apellido = dto.Apellido;
            paciente.TipoDocumentoId = dto.TipoIdentificacionId;
            paciente.NumeroDocumento = dto.NumeroIdentificacion;
            paciente.Telefono = dto.Telefono;
            paciente.Email = dto.Email;
            paciente.Direccion = dto.Direccion;
            paciente.FechaNacimiento = dto.FechaNacimiento;
            paciente.FechaModifica = DateTime.UtcNow;
            paciente.UserModificaId = userIdSesion;

            await _repositorio.PacienteRepository.UpdatePaciente(paciente);
            return dto;
        }
        public async Task<bool> DeletePacienteUseCase(int id)
        {
            var paciente = await _repositorio.PacienteRepository.GetPacienteById(id);
            if (paciente == null)
            {
                throw new Exception($"No se encontró un paciente con el ID {id}");
            }
            await _repositorio.PacienteRepository.DeletePaciente(id);
            return true;
        }
        public async Task<int> CrearPacienteUseCase(CreatePacienteDto dto, int userIdSesion)
        {

            var existingUserByEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUserByEmail != null)
            {
                throw new UserAlreadyExistsException($"El email '{dto.Email}' ya está registrado.");
            }

            var existingOdontologoByDocumento = await _repositorio.OdontologoRepository.GetUserByIdentificacion(dto.NumeroIdentificacion);
            if (existingOdontologoByDocumento != null)
            {
                throw new UserAlreadyExistsException($"El número de identificación '{dto.NumeroIdentificacion}' ya está registrado.");
            }

            var paciente = new Paciente
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                TipoDocumentoId = dto.TipoIdentificacionId,
                NumeroDocumento = dto.NumeroIdentificacion,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion,
                Email = dto.Email,
                FechaNacimiento = dto.FechaNacimiento,
                FechaCrea = DateTime.UtcNow,
                FechaModifica = DateTime.UtcNow,
                EstadoId = EnumGeneral.EstadoActivo,
                UserModificaId = userIdSesion,
                OdontologoId = userIdSesion
            };

            var pacienteId = await _repositorio.PacienteRepository.CreatePaciente(paciente);
            return pacienteId;
        }
    }
}
