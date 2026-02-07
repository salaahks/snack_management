using Snack.DTO.Employe;
using Snack.DTO.Fournisseur;

namespace Snack.Services.FournisseurService
{
	public interface IFournisseurService
	{
		void AjouterFournisseur(FournisseurDTO fournisseurDTO);
		void ModifierFournisseur(FournisseurDTO fournisseurDTO);
		void SupprimerFournisseur(int founisseurID);
		FournisseurDTO AfficherFournisseur(int founisseurID);
		IEnumerable<FournisseurDTO> AfficherToutesLesFournisseurs();
	}
}
