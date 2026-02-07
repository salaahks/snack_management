using Snack.DTO;
using Snack.Helpers;
using Snack.Repositories;
using Snack.Services.FactureService;

namespace Snack.Services
{
    public class PaiementService : IPaiementService
    {
        private readonly IPaiementRepository _repository;
        private readonly IFactureService _factureService;


        public PaiementService(IPaiementRepository repository)
        {

        }
        public PaiementService(IPaiementRepository repository, IFactureService factureService)
        {
            _repository = repository;
            _factureService = factureService;
        }

        public async Task AjouterPaiementAsync(PaiementDTO dto)
        {
            var paiement = PaiementMapper.ToEntity(dto);
            await _repository.AjouterPaiementAsync(paiement);

            // ✅ Générer automatiquement la facture
            await _factureService.GenererFactureDepuisPaiement(dto.IdCommande, dto.ModePaiement);
        }

        public async Task<List<PaiementDTO>> GetPaiementsParCommandeAsync(int idCommande)
        {
            var paiements = await _repository.GetPaiementsParCommandeAsync(idCommande);
            return paiements.Select(PaiementMapper.ToDTO).ToList();
        }
    }
}
