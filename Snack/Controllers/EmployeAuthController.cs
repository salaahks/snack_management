using Microsoft.AspNetCore.Mvc;
using Snack.DTO.Employe;
using Snack.Services.Auth;
using Snack.Repositories;
using Snack.Repository.EmployeRepository;

namespace Snack.Controllers
{
    [Route("api/employe-auth")]
    [ApiController]
    public class EmployeAuthController : ControllerBase
    {
        private readonly IEmployeAuthService _authService;
        private readonly IEmployeRepository _repository;

        public EmployeAuthController(IEmployeAuthService authService, IEmployeRepository repository)
        {
            _authService = authService;
            _repository = repository;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginEmployeDTO dto)
        {
            var employe = _authService.Authenticate(dto.Login, dto.Password);
            if (employe == null)
                return Unauthorized(new { message = "Login ou mot de passe incorrect." });

            HttpContext.Session.SetInt32("EmployeId", employe.IdEmploye);

            return Ok(new
            {
                message = "Connexion réussie",
                nom = employe.Nom,
                prenom = employe.Prenom
            });
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            var id = HttpContext.Session.GetInt32("EmployeId");
            if (id == null)
                return Unauthorized(new { message = "Non connecté" });

            var employe = _repository.GetById(id.Value);
            if (employe == null)
                return NotFound(new { message = "Employé introuvable" });

            return Ok(new
            {
                employe.IdEmploye,
                employe.Nom,
                employe.Prenom,
                employe.Email,
                employe.Poste
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Déconnexion réussie." });
        }
    }
}
