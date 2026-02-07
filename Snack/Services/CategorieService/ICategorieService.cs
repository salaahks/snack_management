using Snack.DTO.Categorie;
using Snack.DTO.Employe;

namespace Snack.Services.CategorieService
{
	public interface ICategorieService
	{
		void AjouterCategorie(CategorieDTO categorieDTO);
		void ModifierCategorie(CategorieDTO categorieDTO);
		void SupprimerCategorie(int categorieId);
		CategorieDTO AfficherCategorie(int categorieId);
		IEnumerable<CategorieDTO> AfficherToutesLesCategories();
	}
}
