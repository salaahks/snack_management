namespace Snack.DTO
{
    public class PaiementDTO
    {
        public int IdPaiement { get; set; }
        public double Montant { get; set; }
        public string ModePaiement { get; set; }
        public DateTime DatePaiement { get; set; }
        public int IdCommande { get; set; }
    }
}
