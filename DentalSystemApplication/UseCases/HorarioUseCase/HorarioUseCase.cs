using DentalSystemApplication.Dtos.Horario;
using DentalSystemApplication.Services.Repositories;
using Microsoft.AspNetCore.Identity;

namespace DentalSystemApplication.UseCases.HorarioUseCase
{
    public class HorarioUseCase
    {
        private readonly IRepositorio _repositorio;
        private readonly UserManager<IdentityUser> _userManager;

        public HorarioUseCase(IRepositorio repositorio, UserManager<IdentityUser> userManager)
        {
            _repositorio = repositorio;
            _userManager = userManager;
        }

        public async Task<List<GetDiaConBloqueDto>> GetHorarioByOdontologoId(int odontologoId)
        {
            var citas = await _repositorio.CitaRepository.GetCitasByOdontologoId(odontologoId);

            var hoy = DateTime.Today;
            var inicioSemana = hoy.AddDays(-(int)hoy.DayOfWeek + (int)DayOfWeek.Monday);
            var finSemana = inicioSemana.AddDays(6);

            var citasSemana = citas
                .Where(c => c.FechaCita.Date >= inicioSemana && c.FechaCita.Date <= finSemana)
                .ToList();

            var horarios = citasSemana.Select(cita => new GetHorariosDto
            {
                Id = cita.Id,
                DiaCita = cita.FechaCita.ToString("dddd"),
                HoraCita = cita.FechaCita.ToString("hh:mm tt"),
                EstadoCita = cita.Estado.Nombre,
                EstadoCitaId = cita.EstadoId,
                PacienteNombre = $"{cita.Paciente.Nombre} {cita.Paciente.Apellido}",
                FechaCita = cita.FechaCita,
            }).ToList();

            var agrupadoPorDia = horarios
                .GroupBy(h => h.DiaCita)
                .Select(grupo => new GetDiaConBloqueDto
                {
                    Dia = grupo.Key,
                    Bloques = grupo
                        .OrderByDescending(x => x.FechaCita)
                        .Take(5)
                        .OrderBy(x => x.FechaCita)
                        .ToList()
                })
                .OrderBy(g => ObtenerOrdenDia(g.Dia)) 
                .ToList();

            return agrupadoPorDia;
        }

        private int ObtenerOrdenDia(string dia)
        {
            switch (dia.ToLower())
            {
                case "lunes": return 1;
                case "martes": return 2;
                case "miércoles":
                case "miercoles": return 3;
                case "jueves": return 4;
                case "viernes": return 5;
                case "sábado":
                case "sabado": return 6;
                case "domingo": return 7;
                default: return 8;
            }
        }
    }
}
