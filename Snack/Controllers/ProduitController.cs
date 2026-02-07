using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using Snack.DTO.Produit;
using Snack.Mapper;
using Snack.Services.ProduitService;

namespace Snack.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProduitController : Controller
	{
		private readonly IProduitService _service;

		public ProduitController(IProduitService service)
		{
			_service = service;
		}

		[HttpPost]
		public IActionResult AjouterProduit([FromBody] ProduitDTO produitDTO)
		{
			_service.AjouterProduit(produitDTO);
			return Ok(new { message = "Produit Ajoute avec success" });
		}

		[HttpPut("{id}")]
		public IActionResult ModifierProduit(int id, [FromBody] ProduitDTO produitDTO)
		{
			produitDTO.IdProduit = id;
			_service.ModifierProduit(produitDTO);
			return Ok(new { message = "Produit modifié avec succès" });
		}
		[HttpPut("activer-desactiver/{idProduit}")]
		public IActionResult ActiverDesactiverProduit(int idProduit, [FromBody] bool statutActif)
		{
			bool statutModifie = _service.ChangerActivedStatus(idProduit, statutActif);

			if (!statutModifie)
				return NotFound("Produit introuvable");

			return Ok(new { message = "Statut du produit mis à jour" });
		}

		[HttpDelete("{id}")]
		public IActionResult SupprimerProduit(int id)
		{
			_service.SupprimerProduit(id);
			return Ok(new { message = "Produit supprimé avec succès" });
		}

		[HttpGet("{id}")]
		public IActionResult AfficherProduit(int id)
		{
			var produitDTO = _service.AfficherProduit(id);
			if (produitDTO == null)
				return NotFound(new { message = "Produit non trouvé." });

			return Ok(produitDTO);
		}
		[HttpGet("by-categorie/{idCategorie}")]
		public ActionResult<IEnumerable<ProduitDTO>> GetProduitsByCategorie(int idCategorie)
		{
			var produits = _service.GetProduitsByCategorie(idCategorie); // méthode dans le service
			return Ok(produits);
		}


		[HttpGet]
		public IActionResult GetAllProduits()
		{
			var produits = _service.AfficherToutesLesProduits();
			return Ok(produits);
		}
		[HttpGet("actifs")]
		public IActionResult GetProduitsActifs()
		{
			try
			{
				var produits = _service.GetProduitsActifs();
				return Ok(produits);
			}
			catch (Exception ex)
			{
				// Vous pouvez gérer les exceptions ici, et retourner un message d'erreur approprié
				return StatusCode(500, "Erreur serveur");
			}
		}
	}
}
