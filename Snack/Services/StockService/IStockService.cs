using Snack.DTO;
using System.Collections.Generic;

namespace Snack.Services
{
	public interface IStockService
	{
		List<StockDTO> GetAll();
		StockDTO GetById(int id);
		void Add(StockDTO stockDTO);
		void Delete(int id);
		Task<bool> UpdateAsync(StockDTO stockDTO);


	}
}
