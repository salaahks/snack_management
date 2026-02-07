using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using Snack.DTO;
using Snack.DTO.Employe;
using Snack.Helpers;
using Snack.Services.EmployeService;

namespace Snack.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class EmployeController : Controller
	{
		private readonly IEmployeService _service;
		private readonly JwtLogin _jwtLogin;

		public EmployeController(IEmployeService service, JwtLogin jwtLogin)
		{
			_service = service;
			_jwtLogin = jwtLogin;
		}

		[HttpPost]
		public IActionResult AjouterEmploye([FromBody] EmployeDTO employeDTO)
		{
			_service.AjouterEmploye(employeDTO);
			return Ok(new { message = "Employe Ajoute avec success" });
		}

		[HttpPut("{id}")]
		public IActionResult ModifierEmploye(int id, [FromBody] EmployeDTO employeDto)
		{
			if (id != employeDto.IdEmploye)
				return BadRequest(new { message = "L'ID ne correspond pas." });

			_service.ModifierEmploye(employeDto);
			return Ok(new { message = "Employé modifié avec succès" });
		}
		[HttpDelete("{id}")]
		public IActionResult SupprimerEmploye(int id)
		{
			_service.SupprimerEmploye(id);
			return Ok(new { message = "Employé supprimé avec succès" });
		}

		[HttpGet("{id}")]
		public IActionResult AfficherEmploye(int id)
		{
			var employeDto = _service.AfficherEmploye(id);
			if (employeDto == null)
				return NotFound(new { message = "Employé non trouvé." });

			return Ok(employeDto);
		}
		[HttpGet]
		public IActionResult AfficherToutesLesEmployes()
		{
			var employes = _service.AfficherToutesLesEmployes();
			return Ok(employes);
		}
		[HttpPost("login")]
		public IActionResult Login(LoginEmployeDTO dto)
		{
			var admin = _service.sauth(dto.Login, dto.Password);
			return Ok("eyeyee");
			
		}
	}
}
