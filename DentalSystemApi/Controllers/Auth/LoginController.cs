using DentalSystemApplication.Dtos.Identity;
using DentalSystemApplication.UseCases.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DentalSystemApi.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly LoginUseCase _loginUseCase;
        public LoginController(LoginUseCase loginUseCase)
        {
            _loginUseCase = loginUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _loginUseCase.ExecuteAsync(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}