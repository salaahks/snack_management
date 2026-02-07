using Snack.DTOs;
using Snack.Models;

namespace Snack.Helpers.Mapper
{
    public static class FactureMapper
    {
        public static FactureDto ToDto(Facture facture)
        {
            return new FactureDto
            {
                IdFacture = facture.IdFacture,
                MontantTotal = facture.MontantTotal,
                DateFacture = facture.DateFacture,
                DatePaiement = facture.DatePaiement,
                ModePaiement = facture.ModePaiement,
                StatutPaiement = facture.StatutPaiement,
                IdCommande = facture.IdCommande
            };
        }

        public static Facture ToEntity(FactureDto dto)
        {
            return new Facture
            {
                IdFacture = dto.IdFacture,
                MontantTotal = dto.MontantTotal,
                DateFacture = dto.DateFacture,
                DatePaiement = dto.DatePaiement,
                ModePaiement = dto.ModePaiement,
                StatutPaiement = dto.StatutPaiement,
                IdCommande = dto.IdCommande
            };
        }
    }
}
