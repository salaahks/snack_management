using Snack.Models;

namespace Snack.Services.FactureService
{
    public interface IFactureService
    {
        Task<Facture> GenererFactureDepuisPaiement(int idCommande, string modePaiement);
        Task<Facture?> ObtenirParCommande(int idCommande);
    }
}
