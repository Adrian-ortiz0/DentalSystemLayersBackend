using DentalSystemApplication.Dtos.Cita;
using DentalSystemApplication.UseCases.CitasUseCase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalSystemApi.Controllers.CitaController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CitaController : ControllerBase
    {
        private readonly CitaUseCase _citaUseCase;

        public CitaController(CitaUseCase citaUseCase)
        {
            _citaUseCase = citaUseCase;
        }

        [HttpGet]
        public async Task<JsonResult> GetAllCitasByOdontologo()
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var citas = await _citaUseCase.GetAllCitasByOdontologoIdUseCase(odontologoIdSesion);
            return new JsonResult(new { Success = true, Citas = citas });
        }
        [HttpGet("{id}")]
        public async Task<JsonResult> GetCitaById(int id)
        {
            var cita = await _citaUseCase.GetCitaByIdUseCase(id);
            if (cita == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = $"No se encontró una cita con el ID {id}" });
            }
            return new JsonResult(new { Success = true, Cita = cita });
        }
        [HttpPost("crear")]
        public async Task<JsonResult> CreateCita([FromBody] CreateCitaDto request)
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var citaId = await _citaUseCase.CreateCitaUseCase(request, odontologoIdSesion);
            return new JsonResult(new { Success = true, CitaId = citaId });
        }
        [HttpPut("actualizar")]
        public async Task<JsonResult> UpdateCita([FromBody] UpdateCitaDto request)
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            try
            {
                var citaActualizada = await _citaUseCase.UpdateCitaUseCase(request, odontologoIdSesion);
                return new JsonResult(new { Success = true, Cita = citaActualizada });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { Success = false, ErrorMessage = ex.Message });
            }
        }
        [HttpDelete("eliminar")]
        public async Task<JsonResult> DeleteCita(int id)
        {
            var resultado = await _citaUseCase.DeleteCitaUseCase(id);
            return new JsonResult(new { Success = false, ErrorMessage = "Funcionalidad no implementada" });
        }
    }
}
