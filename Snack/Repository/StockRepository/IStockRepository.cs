using Snack.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snack.Repositories
{
    public interface IStockRepository
    {
        List<Stock> GetAll();
        Stock GetById(int id);
        void Add(Stock stock);
		Task UpdateAsync(Stock stock);
		void Delete(Stock stock);

        Task<IEnumerable<Stock>> GetLowStockItemsAsync(int seuil);

        // 🔽 Ajout nécessaire
    }
}
