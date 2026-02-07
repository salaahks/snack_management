using Snack.DTO;
using Snack.Models;

namespace Snack.Helpers
{
    public static class PaiementMapper
    {
        public static Paiement ToEntity(PaiementDTO dto)
        {
            return new Paiement
            {
                IdPaiement = dto.IdPaiement,
                Montant = dto.Montant,
                ModePaiement = dto.ModePaiement,
                DatePaiement = dto.DatePaiement,
                IdCommande = dto.IdCommande
            };
        }

        public static PaiementDTO ToDTO(Paiement entity)
        {
            return new PaiementDTO
            {
                IdPaiement = entity.IdPaiement,
                Montant = entity.Montant,
                ModePaiement = entity.ModePaiement,
                DatePaiement = entity.DatePaiement,
                IdCommande = entity.IdCommande
            };
        }
    }
}
