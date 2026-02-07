using Snack.Models;

namespace Snack.Repository.ProduitRepository
{
	public interface IProduitRepository
	{
		void Add(Produit produit);
		void Update(Produit produit);
		void Delete(int id);
		bool SaveChanges();
		Produit GetById(int id);
		IList<Produit> GetAll();
		IList<Produit> GetProduitsActifs();
		IList<Produit> GetProduitsByCategorie(int categorieId);
	}
}
