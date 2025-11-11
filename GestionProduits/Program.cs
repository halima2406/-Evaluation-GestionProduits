using System;
using GestionProduits.Services;
using GestionProduits.Controllers;
using GestionProduits.Views;

namespace GestionProduits
{
    class Program
    {
        static void Main()
        {
          
            CategorieService categorieService = new CategorieService();
            ProduitService produitService = new ProduitService(categorieService);
            
         
            CategorieController categorieController = new CategorieController(categorieService);
            ProduitController produitController = new ProduitController(produitService, categorieService);
            
         
            MenuView menuView = new MenuView();
            
         
            bool continuer = true;
            
            while (continuer)
            {
                menuView.Afficher();
                string choix = menuView.DemanderChoix();
                Console.WriteLine();
                
                switch (choix)
                {
                    case "1":
                        categorieController.Ajouter();
                        break;
                    case "2":
                        categorieController.Lister();
                        break;
                    case "3":
                        produitController.Ajouter();
                        break;
                    case "4":
                        produitController.Lister();
                        break;
                    case "5":
                        produitController.ListerParCategorie();
                        break;
                    case "6":
                        produitController.AfficherLePlusCher();
                        break;
                    case "7":
                        continuer = false;
                        menuView.AfficherAuRevoir();
                        break;
                    default:
                        menuView.AfficherErreur("Option invalide !");
                        break;
                }
                
                
            }
        }
    }
}
