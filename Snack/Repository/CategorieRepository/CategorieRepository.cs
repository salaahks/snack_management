using Snack.Data;
using Snack.Models;

namespace Snack.Repository.CategorieRepository
{
	public class CategorieRepository : ICategorieRepository
	{
		private readonly DbConnexion _context;

		public CategorieRepository(DbConnexion context)
		{
			_context = context;
		}
		public void Add(Categorie categorie)
		{
			_context.Categories.Add(categorie);
			_context.SaveChanges();
		}
		public void Update(Categorie categorie)
		{ 
				_context.Categories.Update(categorie);
				_context.SaveChanges();
		}
		public void Delete(int id)
		{
			var categorie = _context.Categories.FirstOrDefault(e => e.IdCategorie == id);
			if (categorie != null)
			{
				_context.Categories.Remove(categorie);
				_context.SaveChanges();
			}
		}
		public Categorie GetById(int id)
		{
			return _context.Categories.FirstOrDefault(e => e.IdCategorie == id);
		}
		public IEnumerable<Categorie> GetAll()
		{
			return _context.Categories.ToList();
		}
	}
}
