namespace Snack.DTO
{
	public class StockDTO
	{
		public int IdStock { get; set; }
		public string Libelle { get; set; }
		public double QuantiteDisponible { get; set; }
		public int QuantiteReservee { get; set; }
		public DateTime DateMiseAJour { get; set; }
		public double PrixUnitaire { get; set; }
		public string Image { get; set; }
	}
}
