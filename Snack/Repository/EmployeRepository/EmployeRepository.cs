using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Models;

namespace Snack.Repository.EmployeRepository
{
	public class EmployeRepository : IEmployeRepository
	{
		private readonly DbConnexion _context;

		public EmployeRepository(DbConnexion context)
		{
			_context = context;
		}

		public void Add(Employe employe)
		{
			_context.Employes.Add(employe);
			_context.SaveChanges();
		}
		public void Update(Employe employe)
		{
				_context.Employes.Update(employe);
				_context.SaveChanges();
		}
		public void Delete(int id)
		{
			var employe = _context.Employes.FirstOrDefault(e => e.IdEmploye == id);
			if (employe != null)
			{
				_context.Employes.Remove(employe);
				_context.SaveChanges();
			}
		}
		public IEnumerable<Employe> GetAll()
		{
			return _context.Employes.ToList();
		}
        public Employe GetByLogin(string login)
        {
            return _context.Employes.FirstOrDefault(e => e.Login == login);
        }

        public Employe GetById(int id)
        {
            return _context.Employes.Find(id);
        }
        public Employe GetByEmail(string login)
		{
			return _context.Employes.FirstOrDefault(e => e.Login == login);
		}
	}
}
