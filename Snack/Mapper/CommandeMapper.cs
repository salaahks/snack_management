using Snack.DTO;
using Snack.Models;
using System.Linq;

namespace Snack.Helpers
{
	public static class CommandeMapper
	{
		// Conversion de CommandeDTO en Commande (Entity)
		public static Commande ToEntity(CommandeDTO dto) => new Commande
		{
			IdCommande = dto.IdCommande ?? 0,
			NumCommande = dto.NumCommande,
			DateCommande = dto.DateCommande,
			StatutCommande = dto.StatutCommande,
			MontantTotal = dto.MontantTotal,
			TypeCommande = dto.TypeCommande,
			CommandeProduits = dto.Produits.Select(p => new CommandeProduit
			{
				IdProduit = p.IdProduit,
				Quantite = p.Quantite
			}).ToList()
		};


		public static CommandeDTO ToDTO(Commande entity) => new CommandeDTO
		{
			IdCommande = entity.IdCommande,
			NumCommande = entity.NumCommande,
			DateCommande = entity.DateCommande,
			StatutCommande = entity.StatutCommande,
			MontantTotal = entity.MontantTotal,
			TypeCommande = entity.TypeCommande,
			Produits = entity.CommandeProduits.Select(cp => new CommandeProduitDTO
			{
				IdProduit = cp.IdProduit,
				Quantite = cp.Quantite,
				Libelle = cp.Produit?.Libelle,  // Assurez-vous que Produit est inclus dans la requête
				Prix = cp.Produit?.Prix ?? 0    // Si Produit est null, on met un prix de 0
			}).ToList()
		};
	 public static void UpdateEntity(Commande entity, CommandeDTO dto)
		{
			entity.NumCommande = dto.NumCommande;
			entity.DateCommande = dto.DateCommande;
			entity.StatutCommande = dto.StatutCommande;
			entity.MontantTotal = dto.MontantTotal;
			entity.TypeCommande = dto.TypeCommande;

			entity.CommandeProduits = dto.Produits.Select(p => new CommandeProduit
			{
				IdProduit = p.IdProduit,
				Quantite = p.Quantite
			}).ToList();
		}
	}
}
