
using Kanshi.DTOs;
using Kanshi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Kanshi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // Connexion
        [HttpPost("login")]
        public async Task<IActionResult> LoginGlobal([FromBody] LoginDTO loginDTO)
        {
            var response = await _authService.LoginAsync(
                loginDTO.RegistrationNumber,
                loginDTO.Password
            );

            if (response == null)
            {
                return Unauthorized(new
                {
                    message = "Numéro de matricule ou mot de passe incorrect."
                });
            }

            return Ok(response);
        }

        // Vérification du token et récupération de l'utilisateur connecté
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var registrationNumber = User.FindFirst(ClaimTypes.Name)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (id == null || role == null)
            {
                return Unauthorized(new
                {
                    message = "Informations utilisateur introuvables dans le token."
                });
            }

            return Ok(new
            {
                id,
                registrationNumber,
                role
            });
        }
    }
}
