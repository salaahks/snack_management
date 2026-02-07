using Snack.DTO.Employe;
using Snack.DTO.Produit;
using Snack.Models;

namespace Snack.Services.ProduitService
{
    public interface IProduitService
    {
        void AjouterProduit(ProduitDTO produitDTO);
        void ModifierProduit(ProduitDTO produitDTO);
        void SupprimerProduit(int produitID);
        ProduitDTO AfficherProduit(int produitID);
        bool ChangerActivedStatus(int idProduit, bool activedStatus);
        IList<ProduitDTO> GetProduitsByCategorie(int idCategorie);
        IList<ProduitDTO> AfficherToutesLesProduits();
        IList<Produit> GetProduitsActifs();

    }
}