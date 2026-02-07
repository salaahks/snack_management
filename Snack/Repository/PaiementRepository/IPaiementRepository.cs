using Snack.Models;

namespace Snack.Repositories
{
    public interface IPaiementRepository
    {
        Task AjouterPaiementAsync(Paiement paiement);
        Task<List<Paiement>> GetPaiementsParCommandeAsync(int idCommande);
    }
}
