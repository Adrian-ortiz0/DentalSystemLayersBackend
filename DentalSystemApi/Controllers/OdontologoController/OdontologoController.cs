using DentalSystemApplication.Dtos.Odontologo;
using DentalSystemApplication.UseCases.Odontologos;
using DentalSystemApplication.UseCases.TipoDocumentoUseCase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalSystemApi.Controllers.OdontologoController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OdontologoController : ControllerBase
    {
        private readonly OdontologoUseCase _OdontologoUseCase;
        private readonly TipoDocumentoUseCase _tipoDocumentoUseCase;

        public OdontologoController(OdontologoUseCase OdontologoUseCase, TipoDocumentoUseCase tipoDocumentoUseCase)
        {
            _OdontologoUseCase = OdontologoUseCase;
            _tipoDocumentoUseCase = tipoDocumentoUseCase;
        }

        [HttpGet]
        public async Task<JsonResult> GetAllOdontologos()
        {
            var odontologos = await _OdontologoUseCase.GetAllOdontologosUseCase();
            return new JsonResult(new { Success = true, Odontologos = odontologos });
        }
        
        [HttpPost("crear")]
        public async Task<JsonResult> CreateOdontologo([FromBody] CreateOdontologoDto request)
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var odontologoId = await _OdontologoUseCase.ExecuteAsync(request, odontologoIdSesion);
            return new JsonResult(new { Success = true, OdontologoId = odontologoId });
        }

        [HttpGet("get-by-id")]
        public async Task<JsonResult> GetOdontologoById(int id)
        {
            var odontologo = await _OdontologoUseCase.GetOdontologoByIdUseCase(id);
            return new JsonResult(new { Success = true, Odontologo = odontologo });
        }

        [HttpGet("stats")]
        public async Task<JsonResult> GetOdontologoStatsById(int id)
        {
            var stats = await _OdontologoUseCase.GetOdontologoStats(id);
            return new JsonResult(new { Success = true, Stats = stats });
        }

        [HttpPut("actualizar")]
        public async Task<JsonResult> UpdateOdontologos([FromBody] UpdateOdontologoDto dto)
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var odontologoActualizado = await _OdontologoUseCase.UpdateOdontologoUseCase(dto, odontologoIdSesion);
            return new JsonResult(new { Success = true, Odontologo = odontologoActualizado });
        }

        [HttpDelete("eliminar")]
        public async Task<JsonResult> DeleteOdontologo(int id)
        {
            var resultado = await _OdontologoUseCase.DeleteOdontologoUseCase(id);
            return new JsonResult(new { Success = resultado });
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
