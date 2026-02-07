using Snack.DTO.Categorie;
using Snack.Models;

namespace Snack.Mapper
{
	public static class CategorieMapper
	{
		public static Categorie ToModel(CategorieDTO categorieDTO)
		{
			return new Categorie
			{	
				Libelle = categorieDTO.Libelle,
				Image = categorieDTO.Image
			};
		}

		public static CategorieDTO ToDTO(Categorie categorie)
		{
			return new CategorieDTO
			{
				IdCategorie = categorie.IdCategorie,
				Libelle = categorie.Libelle,
				Image = categorie.Image
			};
		}

		public static void UpdateModel(Categorie categorie, CategorieDTO categorieDTO)
		{
			categorie.Libelle = categorieDTO.Libelle;
			categorie.Image = categorieDTO.Image;
		}
	}
}
