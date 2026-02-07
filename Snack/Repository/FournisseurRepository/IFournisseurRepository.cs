using Snack.Models;

namespace Snack.Repository.FournisseurRepository
{
	public interface IFournisseurRepository
	{
		void Add(Fournisseur fournisseur);
		void Update(Fournisseur fournisseur);
		void Delete(int id);
		IEnumerable<Fournisseur> GetAll();
		Fournisseur GetById(int id);
	}
}
