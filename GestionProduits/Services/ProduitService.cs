using System.Collections.Generic;
using System.Linq;
using GestionProduits.Entities;

namespace GestionProduits.Services
{
    public class ProduitService
    {
        private List<Produit> produits;
        private int prochainId;
        private CategorieService categorieService;
        
        public ProduitService(CategorieService catService)
        {
            produits = new List<Produit>();
            prochainId = 1;
            categorieService = catService;
        }
        
      
        public Produit Ajouter(string libelle, decimal prix, int qteStock, int categorieId)
        {
            Categorie categorie = categorieService.TrouverParId(categorieId);
            
            if (categorie == null)
                return null;
            
            Produit nouveauProduit = new Produit
            {
                Id = prochainId,
                Libelle = libelle,
                Prix = prix,
                QteStock = qteStock,
                Categorie = categorie
            };
            
            produits.Add(nouveauProduit);
            prochainId++;
            
            return nouveauProduit;
        }
        
      
        public List<Produit> ObtenirTout()
        {
            return produits;
        }
        

        public List<Produit> ObtenirParCategorie(int categorieId)
        {
            List<Produit> produitsCategorie = new List<Produit>();
            
            foreach (Produit prod in produits)
            {
                if (prod.Categorie.Id == categorieId)
                {
                    produitsCategorie.Add(prod);
                }
            }
            
            return produitsCategorie;
        }
        

        public Produit TrouverLePlusCher()
        {
            if (produits.Count == 0)
                return null;
            
            
            Produit produitPlusCher = produits[0];
            
           
            foreach (Produit prod in produits)
            {
                if (prod.Prix > produitPlusCher.Prix)
                {
                    produitPlusCher = prod;
                }
            }
            
            return produitPlusCher;
        }

        
        
        public int Compter()
        {
            return produits.Count;
        }
    }
}
