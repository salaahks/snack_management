using Microsoft.AspNetCore.Mvc;
using Snack.DTO.Categorie;
using Snack.Services.CategorieService;

namespace Snack.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CategorieController : Controller
	{
			private readonly ICategorieService _service;

			public CategorieController(ICategorieService service)
			{
				_service = service;
			}

			[HttpPost]
			public IActionResult AjouterCategorie([FromBody] CategorieDTO categorieDTO)
			{
				_service.AjouterCategorie(categorieDTO);
				return Ok(new { message = "Categorie Ajoute avec success" });
			}

			[HttpPut("{id}")]
			public IActionResult ModifierCategorie(int id, [FromBody] CategorieDTO categorieDTO)
			{
				if (id != categorieDTO.IdCategorie)
					return BadRequest(new { message = "L'ID ne correspond pas." });

				_service.ModifierCategorie(categorieDTO);
				return Ok(new { message = "Categorie modifié avec succès" });
			}
			[HttpDelete("{id}")]
			public IActionResult SupprimerCategorie(int id)
			{
				_service.SupprimerCategorie(id);
				return Ok(new { message = "Categorie supprimé avec succès" });
			}

			[HttpGet("{id}")]
			public IActionResult AfficherCategorie(int id)
			{
				var categorieDTO = _service.AfficherCategorie(id);
				if (categorieDTO == null)
					return NotFound(new { message = "Categorie non trouvé." });

				return Ok(categorieDTO);
			}
			[HttpGet]
			public IActionResult AfficherToutesLesCategories()
			{
				var categorie = _service.AfficherToutesLesCategories();
				return Ok(categorie);
			}
		}
}
