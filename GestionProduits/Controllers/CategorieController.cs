using System;
using GestionProduits.Services;
using GestionProduits.Views;

namespace GestionProduits.Controllers
{
    public class CategorieController
    {
        private CategorieService service;
        private CategorieView view;
        
        public CategorieController(CategorieService categorieService)
        {
            service = categorieService;
            view = new CategorieView();
        }
        
     
        public void Ajouter()
        {
            Console.WriteLine("\nAJOUTER UNE CATEGORIE");
            
            string libelle = view.DemanderLibelle();
            
            var categorie = service.Ajouter(libelle);
            
            view.AfficherSuccesAjout(categorie);
        }
        
        
        public void Lister()
        {
            Console.WriteLine("\n LISTE DES CATEGORIES");
            
            var categories = service.ObtenirToutCategies();
            
            if (categories.Count == 0)
            {
                view.AfficherListeVide();
                return;
            }
            
            view.AfficherListe(categories);
        }
    }
}
