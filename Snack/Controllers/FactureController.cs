using Microsoft.AspNetCore.Mvc;
using Snack.Helpers.Mapper;
using Snack.Services.FactureService;
using Snack.Services.PdfService;
using Snack.Services.PdfService;

namespace Snack.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class FactureController : ControllerBase
	{
		private readonly IFactureService _factureService;
		private readonly IFacturePdfService _pdfService;

		public FactureController(IFactureService factureService, IFacturePdfService pdfService)
		{
			_factureService = factureService;
			_pdfService = pdfService;
		}

		[HttpPost("generer")]
		public async Task<IActionResult> GenererFacture(int idCommande, [FromQuery] string modePaiement)
		{
			var facture = await _factureService.GenererFactureDepuisPaiement(idCommande, modePaiement);
			return Ok(FactureMapper.ToDto(facture));
		}

		[HttpGet("commande/{idCommande}")]
		public async Task<IActionResult> GetParCommande(int idCommande)
		{
			var facture = await _factureService.ObtenirParCommande(idCommande);
			if (facture == null) return NotFound();
			return Ok(FactureMapper.ToDto(facture));
		}
		[HttpGet("{idCommande}/export-pdf")]
		public async Task<IActionResult> ExporterPdf(int idCommande)
		{
			var facture = await _factureService.ObtenirParCommande(idCommande);
			if (facture == null) return NotFound();

			var pdf = _pdfService.GenererPdf(facture);
			return File(pdf, "application/pdf", $"Facture_{idCommande}.pdf");
		}
	}
}