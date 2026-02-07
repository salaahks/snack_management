using Microsoft.AspNetCore.Mvc;
using Snack.DTO;
using Snack.Services;

namespace Snack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaiementController : ControllerBase
    {
        private readonly IPaiementService _service;

        public PaiementController(IPaiementService service)
        {
            _service = service;
        }

        // Ajouter un paiement
        [HttpPost]
        public async Task<IActionResult> AjouterPaiement([FromBody] PaiementDTO dto)
        {
            await _service.AjouterPaiementAsync(dto);
            return Ok(new { message = "Paiement ajouté avec succès." });
        }

        //  Voir tous les paiements d'une commande
        [HttpGet("commande/{idCommande}")]
        public async Task<IActionResult> GetPaiementsParCommande(int idCommande)
        {
            var paiements = await _service.GetPaiementsParCommandeAsync(idCommande);
            return Ok(paiements);
        }
    }
}
