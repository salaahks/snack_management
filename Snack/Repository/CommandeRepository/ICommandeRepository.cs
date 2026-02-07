using System.Collections.Generic;
using System.Threading.Tasks;
using Snack.Models;
using Snack.DTO;

namespace Snack.Repositories
{
	public interface ICommandeRepository
	{
		Task<List<Commande>> GetAllAsync();
		Task<Commande> GetByIdAsync(int id);
		Task AddAsync(Commande commande);

		// 👇 Optionnel : pour la mise à jour avec produits
		Task<bool> UpdateWithProduitsAsync(CommandeDTO dto);
		Task DeleteAsync(int id);



	}
}
