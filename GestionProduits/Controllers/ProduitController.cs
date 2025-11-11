using System;
using GestionProduits.Services;
using GestionProduits.Views;

namespace GestionProduits.Controllers
{
    public class ProduitController
    {
        private ProduitService service;
        private CategorieService categorieService;
        private ProduitView view;
        
        public ProduitController(ProduitService produitService, CategorieService catService)
        {
            service = produitService;
            categorieService = catService;
            view = new ProduitView();
        }
        
      
        public void Ajouter()
        {
            Console.WriteLine("\nAJOUTER UN PRODUIT");
            
            if (categorieService.Compter() == 0)
            {
                Console.WriteLine("créer d'abord une catégorie");
                return;
            }
            
            string libelle = view.DemanderLibelle();
            decimal prix = view.DemanderPrix();
            int qteStock = view.DemanderQuantite();
            
        
            var categories = categorieService.ObtenirToutCategies();
            view.AfficherCategories(categories);
            
            int categorieId = view.DemanderCategorieId();
            
            var produit = service.Ajouter(libelle, prix, qteStock, categorieId);
            
            if (produit == null)
            {
                Console.WriteLine("Catégorie introuvable");
                return;
            }
            
            view.AfficherSuccesAjout(produit);
        }
        
       
        public void Lister()
        {
            Console.WriteLine("\nLISTE DES PRODUITS");
            
            var produits = service.ObtenirTout();
            
            if (produits.Count == 0)
            {
                view.AfficherListeVide();
                return;
            }
            
            view.AfficherListe(produits);
        }
        
       
        public void ListerParCategorie()
        {
            Console.WriteLine("\n PRODUITS PAR CATEGORIE");
            
            if (categorieService.Compter() == 0)
            {
                Console.WriteLine("Aucune catégorie disponible !");
                return;
            }
            
            var categories = categorieService.ObtenirToutCategies();
            view.AfficherCategories(categories);
            
            int categorieId = view.DemanderCategorieId();
            
            var categorie = categorieService.TrouverParId(categorieId);
            
            if (categorie == null)
            {
                Console.WriteLine("Catégorie introuvable !");
                return;
            }
            
            var produits = service.ObtenirParCategorie(categorieId);
            
            Console.WriteLine($"\nProduits de '{categorie.Libelle}' :");
            
            if (produits.Count == 0)
            {
                Console.WriteLine("Aucun produit dans cette catégorie.");
                return;
            }
            
            view.AfficherListeSimple(produits);
        }
        
      
        public void AfficherLePlusCher()
        {
            Console.WriteLine("\nPRODUIT LE PLUS CHER");
            
            var produit = service.TrouverLePlusCher();
            
            if (produit == null)
            {
                view.AfficherListeVide();
                return;
            }
            
            view.AfficherDetail(produit);
        }
    }
}
