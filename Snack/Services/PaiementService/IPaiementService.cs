using Snack.DTO;


namespace Snack.Services
{
    public interface IPaiementService
    {
        Task AjouterPaiementAsync(PaiementDTO dto);
        Task<List<PaiementDTO>> GetPaiementsParCommandeAsync(int idCommande);
    }
}
