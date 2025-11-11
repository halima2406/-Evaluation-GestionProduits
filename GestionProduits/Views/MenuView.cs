using System;

namespace GestionProduits.Views
{
    public class MenuView
    {
        public void Afficher()
        {
           
            Console.WriteLine("   GESTION DE PRODUITS");

            Console.WriteLine("1. Ajouter Categorie");
            Console.WriteLine("2. Liste Categories");
            Console.WriteLine("3. Ajouter Produit");
            Console.WriteLine("4. Lister Produits");
            Console.WriteLine("5. Lister produits par categorie");
            Console.WriteLine("6. Produit le plus cher");
            Console.WriteLine("7. Quitter");
          
        }
        
        public string DemanderChoix()
        {
            Console.Write("Faite un choix: ");
            return Console.ReadLine();
        }
        
        public void AfficherErreur(string message)
        {
            Console.WriteLine($"{message}");
        }
        
        public void AfficherAuRevoir()
        {
            Console.WriteLine("Au revoir");
        }
        
        
    }
}
