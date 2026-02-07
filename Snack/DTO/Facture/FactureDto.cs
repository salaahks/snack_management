namespace Snack.DTOs
{
    public class FactureDto
    {
        public int IdFacture { get; set; }
        public double MontantTotal { get; set; }
        public DateTime DateFacture { get; set; }
        public DateTime? DatePaiement { get; set; }
        public string ModePaiement { get; set; }
        public string StatutPaiement { get; set; }
        public int IdCommande { get; set; }
    }
}
