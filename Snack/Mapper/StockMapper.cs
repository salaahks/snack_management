using Snack.DTO;
using Snack.Models;

namespace Snack.Helpers
{
	public static class StockMapper
	{
		public static StockDTO ToDTO(Stock stock)
		{
			return new StockDTO
			{
				IdStock = stock.IdStock,
				Libelle = stock.Libelle,
				QuantiteDisponible = stock.QuantiteDisponible,
				QuantiteReservee = stock.QuantiteReservee,
				DateMiseAJour = stock.DateMiseAJour,
				PrixUnitaire = stock.PrixUnitaire,
				Image = stock.Image,

			};
		}

		public static Stock ToEntity(StockDTO stockDTO)
		{
			return new Stock
			{
				IdStock = stockDTO.IdStock,
				Libelle = stockDTO.Libelle,
				QuantiteDisponible = stockDTO.QuantiteDisponible,
				QuantiteReservee = stockDTO.QuantiteReservee,
				DateMiseAJour = stockDTO.DateMiseAJour,
				PrixUnitaire = stockDTO.PrixUnitaire,
				Image = stockDTO.Image,
			};
		}
	}
}
