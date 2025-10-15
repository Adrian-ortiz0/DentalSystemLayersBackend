using DentalSystemApplication.Dtos.Identity;
using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DentalSystemApplication.UseCases.Identity
{
    public class LoginUseCase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IRepositorio _repositories;
        public LoginUseCase(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, IConfiguration configuration, IRepositorio repositorio)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _repositories = repositorio;
        }
        public async Task<LoginResponseDto> ExecuteAsync(LoginRequestDto loginDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(loginDto?.UserName) || string.IsNullOrWhiteSpace(loginDto?.Password))
                {
                    return new LoginResponseDto{Success = false,ErrorMessage = "El usuario y la contraseña son requeridos."};
                }
                
                Odontologo odontologo = await _repositories.OdontologoRepository.GetUserByUsername(loginDto.UserName.ToLower());
                if (odontologo == null)
                {
                    return new LoginResponseDto{ Success = false, ErrorMessage = "El usuario no está registrado como odontólogo."};
                }

                var user = await _userManager.FindByNameAsync(loginDto.UserName.ToLower());
                if (user == null)
                {
                    return new LoginResponseDto{Success = false, ErrorMessage = "Usuario no encontrado en el sistema."};
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
                if (!result.Succeeded)
                {
                    return new LoginResponseDto{Success = false, ErrorMessage = "Credenciales inválidas."};
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, odontologo.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("odontologoId", odontologo.Id.ToString())
                };

                var roles = await _userManager.GetRolesAsync(user);
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var expiration = DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpireMinutes"] ?? "60")
                );

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: expiration,
                    signingCredentials: creds
                );

                return new LoginResponseDto
                {
                    Success = true,
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    Expiration = expiration,
                    OdontologoId = odontologo.Id,
                    NombreCompleto = $"{odontologo.Nombre} {odontologo.Apellido}",
                    Especialidad = odontologo.Especialidad
                };
            }
            catch (Exception ex)
            {
                return new LoginResponseDto{ Success = false, ErrorMessage = $"Error inesperado: {ex.Message}" };
            }
        }
    }
}
