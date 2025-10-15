using DentalSystemApplication.UseCases.HorarioUseCase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalSystemApi.Controllers.HorariosController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class HorarioController : ControllerBase
    {
        private readonly HorarioUseCase _horarioUseCase;

        public HorarioController(HorarioUseCase horarioUseCase)
        {
            _horarioUseCase = horarioUseCase;
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerHorariosPorOdontologo()
        {
            var odontologoClaim = User.FindFirst("odontologoId");
            if (odontologoClaim == null)
            {
                return new JsonResult(new { Success = false, ErrorMessage = "Odontólogo en sesión no encontrado" });
            }
            int odontologoIdSesion = int.Parse(odontologoClaim.Value);
            var horarios = await _horarioUseCase.GetHorarioByOdontologoId(odontologoIdSesion);
            return new JsonResult(new { Success = true, Horarios = horarios });
        }
    }
}
