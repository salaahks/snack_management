using Snack.Models;

namespace Snack.Services.PdfService
{
	public interface IFacturePdfService
	{
		byte[] GenererPdf(Facture facture);
	}
}