using Snack.Data;
using Snack.Models;

namespace Snack.Repository.FournisseurRepository
{
	public class FournisseurRepository : IFournisseurRepository
	{
		private readonly DbConnexion _context;

		public FournisseurRepository(DbConnexion context)
		{
			_context = context;
		}
		public void Add(Fournisseur fournisseur)
		{
			_context.Fournisseurs.Add(fournisseur);
			_context.SaveChanges();
		}
		public void Update(Fournisseur fournisseur)
		{
				_context.Fournisseurs.Update(fournisseur);
				_context.SaveChanges();
		}
		public void Delete(int id)
		{
			var fournisseur = _context.Fournisseurs.FirstOrDefault(e => e.IdFournisseur == id);
			if (fournisseur != null)
			{
				_context.Fournisseurs.Remove(fournisseur);
				_context.SaveChanges();
			}
		}
		public IEnumerable<Fournisseur> GetAll()
		{
			return _context.Fournisseurs.ToList();
		}
		public Fournisseur GetById(int id)
		{
			return _context.Fournisseurs.FirstOrDefault(e => e.IdFournisseur == id);
		}
	}
}
