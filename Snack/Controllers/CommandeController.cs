using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Snack.DTO;

using Snack.Services;

namespace Snack.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CommandeController : ControllerBase
	{
		private readonly ICommandeService _commandeService;
		private readonly ILogger<CommandeController> _logger;

		public CommandeController(ICommandeService commandeService, ILogger<CommandeController> logger)
		{
			_commandeService = commandeService;
			_logger = logger;
		}

		//  Récupérer toutes les commandes
		[HttpGet]
		public async Task<ActionResult<List<CommandeDTO>>> GetAll()
		{
			var commandes = await _commandeService.GetAllAsync();
			return Ok(commandes);
		}

		//  Récupérer une commande par ID
		[HttpGet("{id}")]
		public async Task<ActionResult<CommandeDTO>> GetById(int id)
		{
			var commande = await _commandeService.GetByIdAsync(id);
			if (commande == null)
				return NotFound(new { message = "Commande non trouvée." });

			return Ok(commande);
		}

		//  Ajouter une commande
		[HttpPost]
		public async Task<IActionResult> Add([FromBody] CommandeDTO dto)
		{
			if (dto == null)
				return BadRequest(new { message = "Données invalides." });

			var createdCommande = await _commandeService.AddAsync(dto);

			if (createdCommande == null)
				return StatusCode(500, new { message = "Erreur lors de la création de la commande." });

			return Ok(createdCommande);
		}


		// Modifier une commande
		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, [FromBody] CommandeDTO dto)
		{
			if (dto == null || id != dto.IdCommande)
				return BadRequest(new { message = "L'ID ne correspond pas ou les données sont invalides." });

			var updated = await _commandeService.UpdateAsync(dto);
			if (!updated)
				return NotFound(new { message = "Commande non trouvée." });

			return Ok(new { message = "Commande modifiée avec succès." });
		}

		// Supprimer une commande
		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			var deleted = await _commandeService.DeleteAsync(id);
			if (!deleted)
				return NotFound(new { message = "Commande non trouvée." });

			return Ok(new { message = "Commande supprimé avec succès" });
		}
		[HttpGet("stats")]
		public async Task<IActionResult> GetStats()
		{
			var commandes = await _commandeService.GetAllAsync(); 
			var today = DateTime.Today;
			var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
			var startOfMonth = new DateTime(today.Year, today.Month, 1);

			var stats = new
			{
				commandesAujourdhui = commandes.Where(c => c.DateCommande.Date == today).Count(),
				commandesSemaine = commandes.Where(c => c.DateCommande >= startOfWeek).Count(),
				commandesMois = commandes.Where(c => c.DateCommande >= startOfMonth).Count(),

				caAujourdhui = commandes.Where(c => c.DateCommande.Date == today).Sum(c => c.MontantTotal),
				caSemaine = commandes.Where(c => c.DateCommande >= startOfWeek).Sum(c => c.MontantTotal),
				caMois = commandes.Where(c => c.DateCommande >= startOfMonth).Sum(c => c.MontantTotal),
			};

			return Ok(stats);
		}



	}
}
