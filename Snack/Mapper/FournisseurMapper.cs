using Snack.DTO.Fournisseur;
using Snack.Models;

namespace Snack.Mapper
{
	public static class FournisseurMapper
	{
		public static Fournisseur ToModel(FournisseurDTO dto)
		{
			return new Fournisseur
			{
				NomFournisseur = dto.NomFournisseur,
				Adresse = dto.Adresse,
				Email = dto.Email,
				Telephone = dto.Telephone,
				SiteWeb = dto.SiteWeb,
			};
		}
		public static FournisseurDTO ToDTO(Fournisseur fournisseur)
		{
			return new FournisseurDTO
			{
				IdFournisseur = fournisseur.IdFournisseur,
				NomFournisseur = fournisseur.NomFournisseur,
				Adresse = fournisseur.Adresse,
				Email = fournisseur.Email,
				Telephone = fournisseur.Telephone,
				SiteWeb = fournisseur.SiteWeb,
			};
		}
		public static void UpdateModel(Fournisseur fournisseur, FournisseurDTO dto)
		{
			fournisseur.NomFournisseur = dto.NomFournisseur;
			fournisseur.Adresse = dto.Adresse;
			fournisseur.Email = dto.Email;
			fournisseur.Telephone = dto.Telephone;
			fournisseur.SiteWeb = dto.SiteWeb;
		}
	}
}

