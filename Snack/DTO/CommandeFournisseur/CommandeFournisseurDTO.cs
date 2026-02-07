namespace Snack.DTO
{
    public class CommandeFournisseurDTO
    {
        public int? IdCommandeFournisseur { get; set; }
        public DateTime DateCommande { get; set; }
        public string StatutCommande { get; set; }
        public double MontantTotal { get; set; }
        public int IdAdmin { get; set; }
        public int IdFournisseur { get; set; }
    }
}
