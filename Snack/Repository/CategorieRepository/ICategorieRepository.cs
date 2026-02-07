using Snack.Models;

namespace Snack.Repository.CategorieRepository
{
	public interface ICategorieRepository
	{
		void Add(Categorie categorie);
		void Update(Categorie categorie);
		void Delete(int id);
		Categorie GetById(int id);
		IEnumerable<Categorie> GetAll();
	}
}
