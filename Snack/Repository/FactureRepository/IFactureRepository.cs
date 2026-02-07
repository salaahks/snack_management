using Snack.Models;

public interface IFactureRepository
{
    Task<Facture> CreateAsync(Facture facture);
    Task<Facture?> GetByCommandeIdAsync(int idCommande);
}
