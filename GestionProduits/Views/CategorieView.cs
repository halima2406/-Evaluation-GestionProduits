using System;
using System.Collections.Generic;
using GestionProduits.Entities;

namespace GestionProduits.Views
{
    public class CategorieView
    {
        public string DemanderLibelle()
        {
            Console.Write("Libelle de la categorie : ");
            return Console.ReadLine();
        }
        
        public void AfficherSuccesAjout(Categorie categorie)
        {
            Console.WriteLine($"Catégorie '{categorie.Libelle}' ajoutée (ID: {categorie.Id})");
        }
        
        public void AfficherListeVide()
        {
            Console.WriteLine("Aucune catégorie enregistree.");
        }
        
        public void AfficherListe(List<Categorie> categories)
        {
            Console.WriteLine($"{"ID",-5} {"Libelle",-30}");
            Console.WriteLine(new string('-', 35));
            
            foreach (var cat in categories)
            {
                Console.WriteLine($"{cat.Id,-5} {cat.Libelle,-30}");
            }
            
            Console.WriteLine($"\nTotal : {categories.Count} catégories");
        }
    }
}
