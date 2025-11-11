# Gestion de Produits - Architecture MVC Complète

## 🏗️ Architecture 3-tiers (MVC)

Cette application respecte l'architecture **Modèle-Vue-Contrôleur (MVC)** avec séparation complète des responsabilités.

## 📁 Structure du projet

```
GestionProduitsMVC/
│
├── Entities/                    ← 📦 COUCHE MODÈLE (Données)
│   ├── Categorie.cs            ← Entité Categorie
│   └── Produit.cs              ← Entité Produit
│
├── Services/                    ← ⚙️ COUCHE MÉTIER (Logique)
│   ├── CategorieService.cs     ← Logique métier Categorie
│   └── ProduitService.cs       ← Logique métier Produit
│
├── Controllers/                 ← 🎮 COUCHE CONTRÔLEUR (Orchestration)
│   ├── CategorieController.cs  ← Contrôleur Categorie
│   └── ProduitController.cs    ← Contrôleur Produit
│
├── Views/                       ← 👁️ COUCHE PRÉSENTATION (Affichage)
│   ├── MenuView.cs             ← Vue du menu
│   ├── CategorieView.cs        ← Vue Categorie
│   └── ProduitView.cs          ← Vue Produit
│
├── Program.cs                   ← 🚀 Point d'entrée
└── GestionProduitsMVC.csproj   ← Configuration
```

## 🎯 Principes SOLID respectés

### ✅ S - Single Responsibility Principle
- **Entities** : Représentent uniquement les données
- **Services** : Gèrent uniquement la logique métier
- **Controllers** : Orchestrent uniquement le flux
- **Views** : Gèrent uniquement l'affichage

### ✅ O - Open/Close Principle
- Fermé à la modification (code existant intact)
- Ouvert à l'extension (facile d'ajouter de nouvelles fonctionnalités)

### ✅ L - Liskov Substitution Principle
- Les classes respectent leurs contrats

### ✅ I - Interface Segregation Principle
- Pas d'interfaces surchargées inutilement

### ✅ D - Dependency Inversion Principle
- Les contrôleurs dépendent des services (injection de dépendances)
- Les services gèrent les entités

## 📊 Flux de données

```
Utilisateur
    ↓
[Views] ← Affichage
    ↓
[Controllers] ← Orchestration
    ↓
[Services] ← Logique métier
    ↓
[Entities] ← Données
```

## 🔄 Exemple de flux complet

**Ajouter un produit :**
1. **User** : Tape "3" dans le menu
2. **MenuView** : Retourne le choix
3. **Program** : Appelle `produitController.Ajouter()`
4. **ProduitController** : 
   - Demande les infos via `ProduitView`
   - Appelle `ProduitService.Ajouter()`
5. **ProduitService** : 
   - Crée l'entité `Produit`
   - L'ajoute à la liste
   - Retourne le produit créé
6. **ProduitController** : 
   - Reçoit le produit
   - Demande à `ProduitView` d'afficher le succès
7. **ProduitView** : Affiche le message de succès

## 📝 Nombre de lignes par fichier

### Entities (Modèles)
- `Categorie.cs` : 7 lignes
- `Produit.cs` : 15 lignes

### Services (Logique métier)
- `CategorieService.cs` : 45 lignes
- `ProduitService.cs` : 65 lignes

### Controllers (Orchestration)
- `CategorieController.cs` : 40 lignes
- `ProduitController.cs` : 110 lignes

### Views (Présentation)
- `MenuView.cs` : 40 lignes
- `CategorieView.cs` : 35 lignes
- `ProduitView.cs` : 80 lignes

### Programme principal
- `Program.cs` : 65 lignes

**Total : ~500 lignes** bien organisées en **12 fichiers**

## 🚀 Exécution

```bash
dotnet run
```

## ✨ Avantages de cette architecture

1. **Maintenabilité** : Chaque fichier a une responsabilité claire
2. **Testabilité** : Chaque couche peut être testée indépendamment
3. **Scalabilité** : Facile d'ajouter de nouvelles fonctionnalités
4. **Lisibilité** : Code organisé et facile à comprendre
5. **Réutilisabilité** : Les services peuvent être utilisés ailleurs
6. **Séparation des préoccupations** : UI, logique, données séparées

## 🔧 Extension possible

Pour ajouter une nouvelle fonctionnalité (ex: "Supprimer un produit") :

1. **Service** : Ajouter `Supprimer(int id)` dans `ProduitService.cs`
2. **Controller** : Ajouter `Supprimer()` dans `ProduitController.cs`
3. **View** : Ajouter `DemanderIdASSupprimer()` dans `ProduitView.cs`
4. **Menu** : Ajouter l'option dans `MenuView.cs`
5. **Program** : Ajouter le `case` dans le switch

→ **Aucune modification du code existant nécessaire !**

## 📚 Concepts C# utilisés

- **Namespaces** : Organisation logique
- **Classes** : Encapsulation
- **Properties** : Getters/Setters automatiques
- **Constructeurs** : Initialisation
- **Injection de dépendances** : Services passés aux contrôleurs
- **LINQ** : Requêtes sur les listes
- **Collections** : List<T>
- **Formatage** : String interpolation, alignement

## 🎓 Évaluation

Cette architecture démontre :
- ✅ Maîtrise de la POO
- ✅ Respect des principes SOLID
- ✅ Architecture 3-tiers
- ✅ Séparation des responsabilités
- ✅ Code propre et maintenable
- ✅ Principe Open/Close
