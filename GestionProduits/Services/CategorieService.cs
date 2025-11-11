using System.Collections.Generic;
using System.Linq;
using GestionProduits.Entities;

namespace GestionProduits.Services
{
    public class CategorieService
    {
        private List<Categorie> categories;
        private int prochainId;
        
        public CategorieService()
        {
            categories = new List<Categorie>();
            prochainId = 1;
        }
        
       
        public Categorie Ajouter(string libelle)
        {
            Categorie nouvelleCategorie = new Categorie
            {
                Id = prochainId,
                Libelle = libelle
            };
            
            categories.Add(nouvelleCategorie);
            prochainId++;
            
            return nouvelleCategorie;
        }
        
      
        public List<Categorie> ObtenirToutCategies()
        {
            return categories;
        }
        
        
        public Categorie TrouverParId(int id)
        {
            return categories.FirstOrDefault(c => c.Id == id);
        }
        
     
        public int Compter()
        {
            return categories.Count;
        }
    }
}
