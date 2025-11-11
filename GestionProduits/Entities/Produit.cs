namespace GestionProduits.Entities
{
    public class Produit
    {
        public int Id;
        public string Libelle;
        public decimal Prix;
        public int QteStock;
        public Categorie Categorie;
        
        public decimal MontantEnStock()
        {
            return Prix * QteStock;
        }
    }
}
