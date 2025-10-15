using DentalSystemApplication.Dtos.Paciente;
using DentalSystemApplication.UseCases.Odontologos;
using DentalSystemApplication.UseCases.PacientesUseCase;
using DentalSystemApplication.UseCases.TipoDocumentoUseCase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalSystemApi.Controllers.PacienteController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PacienteController : ControllerBase
    {
        private readonly PacientesUseCase _pacientesUseCase;
        private readonly TipoDocumentoUseCase _tipoDocumentoUseCase;
        public PacienteController(PacientesUseCase pacienteUseCase, TipoDocumentoUseCase tipoDocumentoUseCase)
        {
            _pacientesUseCase = pacienteUseCase;
            _tipoDocumentoUseCase = tipoDocumentoUseCase;
        }
        [HttpGet]
        public async Task<JsonResult> GetAllPacientes()
        {
            var pacientes = await _pacientesUseCase.GetAllPacientesUseCase();
            return new JsonResult(new { Success = true, Pacientes = pacientes });
        }
        [HttpPut("actualizar")]
        public async Task<JsonResult> UpdatePaciente([FromBody] UpdatePacienteDto request)
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var pacienteActualizado = await _pacientesUseCase.UpdatePacienteUseCase(request, odontologoIdSesion);
            return new JsonResult(new { Success = true, Paciente = pacienteActualizado });
        }
        [HttpPost("crear")]
        public async Task<JsonResult> CreatePaciente([FromBody] CreatePacienteDto request)
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var pacienteId = await _pacientesUseCase.CrearPacienteUseCase(request, odontologoIdSesion);
            return new JsonResult(new { Success = true, PacienteId = pacienteId });
        }
        [HttpDelete("eliminar")]
        public async Task<JsonResult> DeletePaciente(int id)
        {
            var resultado = await _pacientesUseCase.DeletePacienteUseCase(id);
            return new JsonResult(new { Success = resultado });
        }
        [HttpGet("by-odontologo")]
        public async Task<JsonResult> GetAllPacientesByOdontologo()
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var pacientes = await _pacientesUseCase.GetPacientesByOdontologoIdUseCase(odontologoIdSesion);
            return new JsonResult(new { Success = true, Pacientes = pacientes });
        }
        [HttpGet("get-by-id")]
        public async Task<JsonResult> GetPacienteById(int id)
        {
            var paciente = await _pacientesUseCase.GetPacienteByIdUseCase(id);
            return new JsonResult(new { Success = true, Paciente = paciente });
        }

        #region Método Generales
        [HttpGet("tipo-documentos")]
        public async Task<JsonResult> GetAllTipoDocumentos()
        {
            var tipoDocumentos = await _tipoDocumentoUseCase.GetAllTipoDocumentos();
            return new JsonResult(new { Success = true, TipoDocumentos = tipoDocumentos });
        }
        #endregion
    }
}
