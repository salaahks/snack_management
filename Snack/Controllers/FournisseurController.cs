using Microsoft.AspNetCore.Mvc;
using Snack.DTO.Employe;
using Snack.DTO.Fournisseur;
using Snack.Services.EmployeService;
using Snack.Services.FournisseurService;

namespace Snack.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class FournisseurController : Controller
	{
		private readonly IFournisseurService _service;

		public FournisseurController(IFournisseurService service)
		{
			_service = service;
		}

		[HttpPost]
		public IActionResult AjouterEmploye([FromBody] FournisseurDTO fournisseurDTO)
		{
			_service.AjouterFournisseur(fournisseurDTO);
			return Ok(new { message = "Fournisseur Ajoute avec success" });
		}

		[HttpPut("{id}")]
		public IActionResult ModifierFournisseur(int id, [FromBody] FournisseurDTO fournisseurDTO)
		{
			if (id != fournisseurDTO.IdFournisseur)
				return BadRequest(new { message = "L'ID ne correspond pas." });

			_service.ModifierFournisseur(fournisseurDTO);
			return Ok(new { message = "Fournisseur modifié avec succès" });
		}
		[HttpDelete("{id}")]
		public IActionResult SupprimerFournisseur(int id)
		{
			_service.SupprimerFournisseur(id);
			return Ok(new { message = "Fournisseur supprimé avec succès" });
		}

		[HttpGet("{id}")]
		public IActionResult AfficherFournisseur(int id)
		{
			var fournisseurDTO = _service.AfficherFournisseur(id);
			if (fournisseurDTO == null)
				return NotFound(new { message = "Fournisseur non trouvé." });

			return Ok(fournisseurDTO);
		}
		[HttpGet]
		public IActionResult AfficherToutesLesFournisseurs()
		{
			var fournisseur = _service.AfficherToutesLesFournisseurs();
			return Ok(fournisseur);
		}
	}
}
