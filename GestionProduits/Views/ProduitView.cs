using System;
using System.Collections.Generic;
using GestionProduits.Entities;

namespace GestionProduits.Views
{
    public class ProduitView
    {
        public string DemanderLibelle()
        {
            Console.Write("Libellé du produit : ");
            return Console.ReadLine();
        }
        
        public decimal DemanderPrix()
        {
            Console.Write("Prix : ");
            return decimal.Parse(Console.ReadLine());
        }
        
        public int DemanderQuantite()
        {
            Console.Write("Quantite en stock : ");
            return int.Parse(Console.ReadLine());
        }
        
        public int DemanderCategorieId()
        {
            Console.Write("ID de la catégorie : ");
            return int.Parse(Console.ReadLine());
        }
        
        public void AfficherCategories(List<Categorie> categories)
        {
            Console.WriteLine("\nCatégories disponibles :");
            foreach (var cat in categories)
            {
                Console.WriteLine($"  {cat.Id}. {cat.Libelle}");
            }
        }
        
        public void AfficherSuccesAjout(Produit produit)
        {
            Console.WriteLine($"Produit '{produit.Libelle}' ajouté (ID: {produit.Id})");
        }
        
        public void AfficherListeVide()
        {
            Console.WriteLine("Aucun produit enregistré.");
        }
        
        public void AfficherListe(List<Produit> produits)
        {
            Console.WriteLine($"{"ID",-5} {"Libellé",-20} {"Prix",10} {"Stock",8} {"Catégorie",-15} {"Montant",12}");
            Console.WriteLine(new string('-', 80));
            
            foreach (var prod in produits)
            {
                Console.WriteLine($"{prod.Id,-5} {prod.Libelle,-20} {prod.Prix,10:C} {prod.QteStock,8} {prod.Categorie.Libelle,-15} {prod.MontantEnStock(),12:C}");
            }
            
            Console.WriteLine($"\nTotal : {produits.Count} produits");
        }
        
        public void AfficherListeSimple(List<Produit> produits)
        {
            Console.WriteLine($"{"ID",-5} {"Libellé",-20} {"Prix",10} {"Stock",8} {"Montant",12}");
            Console.WriteLine(new string('-', 65));
            
            foreach (var prod in produits)
            {
                Console.WriteLine($"{prod.Id,-5} {prod.Libelle,-20} {prod.Prix,10:C} {prod.QteStock,8} {prod.MontantEnStock(),12:C}");
            }
            
            Console.WriteLine($"\nTotal : {produits.Count} produit(s)");
        }
        
        public void AfficherDetail(Produit produit)
        {
            Console.WriteLine("Le produit le plus cher est :");
            Console.WriteLine($"\nID          : {produit.Id}");
            Console.WriteLine($"Libellé     : {produit.Libelle}");
            Console.WriteLine($"Prix        : {produit.Prix:C}");
            Console.WriteLine($"Stock       : {produit.QteStock}");
            Console.WriteLine($"Catégorie   : {produit.Categorie.Libelle}");
            Console.WriteLine($"Montant     : {produit.MontantEnStock():C}");
        }
    }
}
