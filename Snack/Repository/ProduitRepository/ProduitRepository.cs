using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Models;

namespace Snack.Repository.ProduitRepository
{
	public class ProduitRepository : IProduitRepository
	{
		private readonly DbConnexion _context;

		public ProduitRepository(DbConnexion context)
		{
			_context = context;
		}
		public void Add(Produit produit)
		{
			// Vérification de la validité de l'ID de la catégorie
			if (produit.IdCategorie <= 0)
			{
				throw new ArgumentException("L'ID de la catégorie spécifiée est invalide.");
			}

			// Recherche de la catégorie dans la base de données
			var categorie = _context.Categories.FirstOrDefault(c => c.IdCategorie == produit.IdCategorie);
			if (categorie == null)
			{
				throw new ArgumentException("La catégorie spécifiée n'existe pas.");
			}

			// Vérification du stock
			if (produit.IdStock != 0)
			{
				var stock = _context.Stocks.FirstOrDefault(s => s.IdStock == produit.IdStock);
				if (stock == null)
				{
					throw new ArgumentException("Le stock spécifié n'existe pas.");
				}
			}

			// Ajout du produit à la base de données
			_context.Produits.Add(produit);
			_context.SaveChanges();
		}



		public void Update(Produit produit)
		{
			_context.Produits.Update(produit);
			_context.SaveChanges();
		}
		public void Delete(int id)
		{
			var produit = _context.Produits.FirstOrDefault(e => e.IdProduit == id);
			if (produit != null)
			{
				_context.Produits.Remove(produit);
				_context.SaveChanges();
			}
		}
		public IList<Produit> GetAll()
		{
			return _context.Produits.Include(p => p.Categorie).Include(p => p.Stock).ToList();
		}
		public Produit GetById(int id)
		{
			return _context.Produits.Include(p => p.Categorie).FirstOrDefault(p => p.IdProduit == id);
		}
		public IList<Produit> GetProduitsByCategorie(int categorieId)
		{
			return _context.Produits
						   .Include(p => p.Categorie) // Inclus la catégorie
						   .Where(p => p.IdCategorie == categorieId)
						   .ToList();
		}
		public bool SaveChanges()
		{
			return _context.SaveChanges() > 0; 
		}
		public IList<Produit> GetProduitsActifs()
		{
			return _context.Produits.Where(p => p.StatutActived == true).ToList();
		}
	}
}