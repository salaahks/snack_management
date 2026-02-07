using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using Snack.DTO.Employe;
using Snack.DTO.Produit;
using Snack.Mapper;
using Snack.Models;
using Snack.Repository.ProduitRepository;

namespace Snack.Services.ProduitService
{
    public class ProduitService : IProduitService
    {
        private readonly IProduitRepository _repository;

        public ProduitService(IProduitRepository repository)
        {
            _repository = repository;
        }
        public void AjouterProduit(ProduitDTO produitDTO)
        {
            Produit produit = ProduitMapper.ToModel(produitDTO);
            _repository.Add(produit);
        }
        public void ModifierProduit(ProduitDTO produitDTO)
        {
            Produit produit = _repository.GetById(produitDTO.IdProduit);
            if (produit == null) throw new Exception("Produit introuvable");
            ProduitMapper.UpdateModel(produit, produitDTO);
            _repository.Update(produit);
        }
        public void SupprimerProduit(int produitID)
        {
            Produit produit = _repository.GetById(produitID);
            if (produit == null) throw new Exception("Produit introuvable");
            _repository.Delete(produit.IdProduit);
        }
        public ProduitDTO AfficherProduit(int produitID)
        {
            Produit produit = _repository.GetById(produitID);
            return ProduitMapper.ToDTO(produit);
        }
        public IList<ProduitDTO> AfficherToutesLesProduits()
        {
            var produit = _repository.GetAll();
            return produit.Select(ProduitMapper.ToDTO).ToList(); ;
        }
        public IList<ProduitDTO> GetProduitsByCategorie(int idCategorie)
        {
            var produits = _repository.GetProduitsByCategorie(idCategorie);
            return produits.Select(ProduitMapper.ToDTO).ToList(); ;
        }
        public bool ChangerActivedStatus(int idProduit, bool statutActif)
        {
            var produit = _repository.GetById(idProduit);
            if (produit == null)
                return false;

            produit.StatutActived = statutActif;
            _repository.Update(produit); // Mise à jour via le repo
            return true;
        }
        public IList<Produit> GetProduitsActifs()
        {
            return _repository.GetProduitsActifs().ToList(); ;
        }
    }
}