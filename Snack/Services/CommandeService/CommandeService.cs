using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.Extensions.Logging;
using Snack.DTO;
using Snack.Helpers;
using Snack.Models;
using Snack.Repositories;
using Snack.Repository;
using Snack.Repository.ProduitRepository;
using Snack.Services.StockService;

namespace Snack.Services
{
    public class CommandeService : ICommandeService
    {
        private readonly ICommandeRepository _commandeRepository;
        private readonly IStockRepository _stockRepository;
        private readonly ILogger<CommandeService> _logger;
        private readonly IStockService _stockService;
        private readonly ISmsService _smsService;
        private readonly IAuth auth;
        private readonly IProduitRepository _produitRepository;


        public CommandeService(IAuth auth,ICommandeRepository commandeRepository, IStockRepository stockRepository, ILogger<CommandeService>logger,IStockService stockService, ISmsService _smsService,IProduitRepository produitRepository)
        {
            _commandeRepository = commandeRepository;
            _stockRepository = stockRepository;
            _produitRepository = produitRepository;
            _logger = logger;
            this.auth = auth;
            this._smsService = _smsService;
        }

        public async Task<List<CommandeDTO>> GetAllAsync()
        {
            var commandes = await _commandeRepository.GetAllAsync();
            return commandes.Select(CommandeMapper.ToDTO).ToList();
        }

        public async Task<CommandeDTO> GetByIdAsync(int id)
        {
            var commande = await _commandeRepository.GetByIdAsync(id);
            return commande != null ? CommandeMapper.ToDTO(commande) : null;
        }

		public async Task<CommandeDTO> AddAsync(CommandeDTO dto)
		{
			var commande = CommandeMapper.ToEntity(dto);
			commande.DateCommande = DateTime.Now;

			double total = 0;

			foreach (var cp in commande.CommandeProduits)
			{
				var produit = _produitRepository.GetById(cp.IdProduit); // Appel synchrone
				if (produit == null) continue;

				// Remplacer cet appel asynchrone par un appel synchrone
				var stock = _stockRepository.GetById(produit.IdStock); // Utilisation synchrone
				if (stock == null) continue;

				if (stock == null) continue;

				double quantiteUtilisee = produit.QuantiteIngredient * cp.Quantite / 1000.0;

				if (stock.QuantiteDisponible >= quantiteUtilisee)
				{
					stock.QuantiteDisponible -= quantiteUtilisee;
					stock.DateMiseAJour = DateTime.Now;
					await _stockRepository.UpdateAsync(stock); // On garde l'update asynchrone ici, si nécessaire

					// Montant total de la commande
					total += cp.Quantite * produit.Prix;

					// Alerte stock faible
					if (stock.QuantiteDisponible < 5)
					{
						string message = $" Le stock de {produit.Libelle} atteint {stock.QuantiteDisponible} kg.";
						string phone = auth.getAdminn().Telephone;
						await _smsService.EnvoyerSmsAsync(message, phone);
					}
				}
				else
				{
					_logger.LogWarning($"❌ Stock insuffisant pour le produit {produit.Libelle}");
					throw new InvalidOperationException($"Stock insuffisant pour le produit {produit.Libelle}");
				}
			}

			commande.MontantTotal = total;

			// Ajout final
			await _commandeRepository.AddAsync(commande);
			_logger.LogInformation($"Commande {commande.IdCommande} ajoutée.");

			return CommandeMapper.ToDTO(commande);
		}


		public async Task<bool> UpdateAsync(CommandeDTO dto)
        {
            var commande = await _commandeRepository.GetByIdAsync(dto.IdCommande.Value);
            if (commande == null)
                return false;

            commande.StatutCommande = dto.StatutCommande;
            commande.MontantTotal = dto.MontantTotal;
            commande.TypeCommande = dto.TypeCommande;
            await _commandeRepository.UpdateWithProduitsAsync(dto);
            _logger.LogInformation($"Commande {commande.IdCommande} mise à jour.");
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var commande = await _commandeRepository.GetByIdAsync(id);
            if (commande == null)
                return false;

            await _commandeRepository.DeleteAsync(id);
            _logger.LogInformation($"Commande {id} supprimée.");
            return true;
        }
    }
}