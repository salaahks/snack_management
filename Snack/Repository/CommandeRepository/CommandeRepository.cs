using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.DTO;
using Snack.Models;

namespace Snack.Repositories
{
	public class CommandeRepository : ICommandeRepository
	{
		private readonly DbConnexion _context;

		public CommandeRepository(DbConnexion context)
		{
			_context = context;
		}

		public async Task<List<Commande>> GetAllAsync()
		{
			return await _context.Commandes
				.Include(c => c.CommandeProduits)
					.ThenInclude(cp => cp.Produit) 
				.ToListAsync();
		}


		public async Task<Commande> GetByIdAsync(int id)
		{
			return await _context.Commandes.Include(c => c.CommandeProduits)
				.ThenInclude(cp => cp.Produit)
				.FirstOrDefaultAsync(c => c.IdCommande == id);
		}

		public async Task AddAsync(Commande commande)
		{
			await _context.Commandes.AddAsync(commande);
			await _context.SaveChangesAsync();
			await _context.Entry(commande)
		.Collection(c => c.CommandeProduits)
		.Query()
		.Include(cp => cp.Produit)
		.LoadAsync();

		}

		public async Task<bool> UpdateWithProduitsAsync(CommandeDTO dto)
		{
			var commande = await _context.Commandes
				.Include(c => c.CommandeProduits)
				.FirstOrDefaultAsync(c => c.IdCommande == dto.IdCommande.Value);

			if (commande == null) return false;

			commande.StatutCommande = dto.StatutCommande;
			commande.MontantTotal = dto.MontantTotal;
			commande.TypeCommande = dto.TypeCommande;

			// Supprimer les anciens produits
			_context.CommandeProduits.RemoveRange(commande.CommandeProduits);

			// Ajouter les nouveaux produits
			foreach (var p in dto.Produits)
			{
				var cp = new CommandeProduit
				{
					IdCommande = commande.IdCommande,
					IdProduit = p.IdProduit,
					Quantite = p.Quantite
				};

				commande.CommandeProduits.Add(cp);
			}

			// Sauvegarder les modifications dans la base de données
			await _context.SaveChangesAsync();
			return true;
		}



		public async Task DeleteAsync(int id)
		{
			var commande = await _context.Commandes.FindAsync(id);
			if (commande != null)
			{
				_context.Commandes.Remove(commande);
				await _context.SaveChangesAsync();
			}
		}
	}
}
