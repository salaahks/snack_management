using Snack.Models;
using Snack.Repository.FactureRepository;
using Snack.Repositories;

namespace Snack.Services.FactureService
{
    public class FactureService : IFactureService
    {
        private readonly IFactureRepository _factureRepository;
        private readonly ICommandeRepository _commandeRepository;

        public FactureService(IFactureRepository factureRepository, ICommandeRepository commandeRepository)
        {
            _factureRepository = factureRepository;
            _commandeRepository = commandeRepository;
        }

        public async Task<Facture> GenererFactureDepuisPaiement(int idCommande, string modePaiement)
        {
            var commande = await _commandeRepository.GetByIdAsync(idCommande);
            if (commande == null) throw new Exception("Commande introuvable");

            var facture = new Facture
            {
                DateFacture = DateTime.Now,
                DatePaiement = DateTime.Now,
                MontantTotal = commande.MontantTotal,
                ModePaiement = modePaiement,
                StatutPaiement = "Payée",
                IdCommande = idCommande
            };

            return await _factureRepository.CreateAsync(facture);
        }

        public async Task<Facture?> ObtenirParCommande(int idCommande)
        {
            return await _factureRepository.GetByCommandeIdAsync(idCommande);
        }
    }
}
