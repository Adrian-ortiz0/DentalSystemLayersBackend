using DentalSystemApplication.Dtos.Odontologo;
using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using DentalSystemDomain.Enums;
using DentalSystemDomain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace DentalSystemApplication.UseCases.Odontologos
{
    public class OdontologoUseCase
    {
        private readonly IRepositorio _repositorio;
        private readonly UserManager<IdentityUser> _userManager;

        public OdontologoUseCase(IRepositorio respoistorio, UserManager<IdentityUser> userManager)
        {
            _repositorio = respoistorio;
            _userManager = userManager;
        }
        public async Task<bool> DeleteOdontologoUseCase(int id)
        {
            var odontologo = await _repositorio.OdontologoRepository.GetOdontologoById(id);
            if (odontologo == null)
            {
                throw new Exception($"No se encontró un odontólogo con el ID {id}");
            }
            await _repositorio.OdontologoRepository.DeleteOdontologo(id);
            return true;
        }
        public async Task<UpdateOdontologoDto> UpdateOdontologoUseCase(UpdateOdontologoDto dto, int userIdSesion)
        {
            var odontologo = await _repositorio.OdontologoRepository.GetOdontologoById(dto.Id);
            if (odontologo == null)
            {
                throw new Exception($"No se encontró un odontólogo con el ID {dto.Id}");
            }

            odontologo.Nombre = dto.Nombre;
            odontologo.Apellido = dto.Apellido;
            odontologo.TipoDocumentoId = dto.TipoIdentificacionId;
            odontologo.NumeroDocumento = dto.NumeroIdentificacion;
            odontologo.Especialidad = dto.Especialidad;
            odontologo.Username = dto.Username;
            odontologo.Telefono = dto.Telefono;
            odontologo.Email = dto.Email;
            odontologo.FechaNacimiento = dto.FechaNacimiento;
            odontologo.FechaModifica = DateTime.UtcNow;
            odontologo.UserModificaId = userIdSesion;

            await _repositorio.OdontologoRepository.UpdateOdontologo(odontologo);

            return dto;
        }

        public async Task<List<Odontologo>> GetAllOdontologosUseCase()
        {
            var odontologos = await _repositorio.OdontologoRepository.GetAllOdontologos();
            return odontologos;
        }

        public async Task<GetOdontologoStatsDto> GetOdontologoStats(int odontologoId)
        {
            var totalCitasOdontologo = await _repositorio.CitaRepository.GetCitasDelDiaByOdontologoId(odontologoId);
            var totalCitasPendiente = await _repositorio.CitaRepository.GetCitasPendientesByOdontologoId(odontologoId);
            var totalPacientesOdontologo = await _repositorio.PacienteRepository.GetPacientesByOdontologoId(odontologoId);
            var totaOdontologos = await _repositorio.OdontologoRepository.GetAllOdontologos();
            return new GetOdontologoStatsDto
            {
                TotalCitasPendientes = totalCitasPendiente.Count,
                CitasHoy = totalCitasOdontologo.Count,
                TotalPacientes = totalPacientesOdontologo.Count,
                TotalOdontologos = totaOdontologos.Count
            };
        }

        public async Task<Odontologo> GetOdontologoByIdUseCase(int id)
        {
            var odontologo = await _repositorio.OdontologoRepository.GetOdontologoById(id);
            return odontologo;
        }

        public async Task<int> ExecuteAsync(CreateOdontologoDto dto, int userIdSesion)
        {

            var existingUserByUsername = await _userManager.FindByNameAsync(dto.Username);
            if(existingUserByUsername != null)
            {
                throw new UserAlreadyExistsException( $"El username '{dto.Username}' ya está registrado.");
            }

            var existingUserByEmail = await _userManager.FindByEmailAsync(dto.Email);
            if(existingUserByEmail != null)
            {
                throw new UserAlreadyExistsException($"El email '{dto.Email}' ya está registrado.");
            }

            var existingOdontologoByDocumento = await _repositorio.OdontologoRepository.GetUserByIdentificacion(dto.NumeroIdentificacion);
            if(existingOdontologoByDocumento != null)
            {
                throw new UserAlreadyExistsException($"El número de identificación '{dto.NumeroIdentificacion}' ya está registrado.");
            }

            var identityUser = new IdentityUser
            {
                UserName = dto.Username,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(identityUser, dto.Password);
            if (!result.Succeeded)
            {
                throw new Exception("Error al crear usuario identity");
            }

            var odontologo = new Odontologo
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Username = dto.Username,
                TipoDocumentoId = dto.TipoIdentificacionId,
                NumeroDocumento = dto.NumeroIdentificacion,
                Especialidad = dto.Especialidad,
                Telefono = dto.Telefono,
                Email = dto.Email,
                FechaNacimiento = dto.FechaNacimiento,
                FechaCrea = DateTime.UtcNow,
                EstadoId = EnumGeneral.EstadoActivo,
                UserModificaId = userIdSesion
            };

            var odontologoId = await _repositorio.OdontologoRepository.CreateOdontologo(odontologo);
            return odontologoId;
        }
    }
}
