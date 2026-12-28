# GestionBibliotheque

Application web de gestion des emprunts de livres d'une bibliothèque universitaire.
Projet de 4e année en ingénierie informatique, EMSI.

## Structure
- `Models/` : `Livre`, `Categorie` (enum), `Exemplaire`, `Etudiant`, `Emprunt`
- `Data/ApplicationDbContext.cs` : tables, index uniques, règles de suppression
- `Data/Roles.cs` : noms des deux rôles ; `Data/ComptesInitiaux.cs` : crée les rôles et le premier
  bibliothécaire au démarrage
- `Controllers/` : `Livres`, `Exemplaires`, `Etudiants`, `Emprunts`, `Home`, `Compte` (connexion,
  mot de passe), `MesEmprunts` (étudiant)
- `Views/` : pages Razor ; `Livres/_ChampsLivre.cshtml` est partagée par Ajouter et Modifier
- `Migrations/` : `InitialCreate`, `AjoutEmprunts`, `AjoutImageLivre`, `AjoutProlongation`,
  `AjoutIdentity`
- `wwwroot/js/site.js` : filtres, vue grille ou tableau, aperçu d'un livre
- `wwwroot/images/couvertures/` : images ajoutées par le formulaire (pas sur GitHub, comme la base :
  à copier à la main avec elle)
- `Program.cs` : services et routage ; `appsettings.json` : connexion à la base

Un livre a plusieurs exemplaires. Un emprunt relie un étudiant à un exemplaire.
Un exemplaire est disponible s'il n'a aucun emprunt avec `DateRetour` vide.

## Versions
Windows, SDK .NET 11.0.101, EF Core 11.0.1, SQL Server LocalDB, Visual Studio 2026
(charge de travail « ASP.NET and web development »).

## Installer et lancer
Le plus simple : double-cliquer sur `demarrer.cmd` (vérifie les outils, crée la base, ajoute
les données, lance le site). `demarrer.cmd -Remplacer` remplace une ancienne base, après une
sauvegarde dans Documents. À la main :
```powershell
dotnet tool install --global dotnet-ef --version 11.0.1
dotnet restore
dotnet ef database update
dotnet run --launch-profile http
```
Ouvrir ensuite http://localhost:5025. Dans Visual Studio : `Update-Database` dans
Package Manager Console, puis `F5`. La base créée est vide :
exécuter `donnees-bibliotheque.sql` (dans SSMS) pour ajouter les données d'exemple.

## Premier bibliothécaire
Une fois par PC, choisir son mot de passe (8 caractères minimum), puis relancer le site :
```powershell
dotnet user-secrets set "Bibliothecaire:MotDePasse" (Read-Host "Mot de passe")
```
Compte : `bibliothecaire@example.com`. Le mot de passe reste sur le PC, jamais dans le code ni sur
GitHub. Il sert seulement à créer le compte : ensuite, utiliser « Changer mon mot de passe ».

## Tester
`dotnet test` (arrêter le site avant), ou **Test > Run All Tests** dans Visual Studio. Les 11 tests des
règles d'emprunt sont dans `GestionBibliotheque.Tests/`, avec une base en mémoire. À la main : ajouter un livre,
un exemplaire et un étudiant, faire un emprunt, puis enregistrer le retour.

## Variables d'environnement
Aucune n'est obligatoire.
- `ASPNETCORE_ENVIRONMENT` : déjà définie dans `Properties/launchSettings.json`
- `Bibliothecaire__MotDePasse` : facultative, remplace le secret `Bibliothecaire:MotDePasse`
- `ConnectionStrings__DefaultConnection` : facultative, remplace la connexion à la base

## Fonctionnalités
- Livres : ajouter, modifier, supprimer, rechercher (ISBN unique)
- Image de couverture facultative. Sans image, elle est cherchée avec
  l'ISBN chez Amazon, puis Open Library ; sinon, une couverture dessinée en CSS
- Exemplaires et étudiants : liste et ajout
- Emprunts : enregistrement, date limite à 14 jours, retour, affichage du retard
- Règles (`EmpruntsController`) : 3 livres maximum, blocage si un livre est en retard, une seule
  prolongation de 7 jours si l'emprunt n'est ni rendu ni en retard (`PeutProlonger` dans `Emprunt.cs`)
- Lien « En retard seulement » : `/Emprunts?retard=true`
- Un livre déjà emprunté ne peut pas être supprimé
- Connexion (Identity) : sans compte, on voit seulement la page de connexion. Le bibliothécaire gère
  tout ; l'étudiant consulte les livres et « Mes emprunts ». Compte bloqué 5 minutes après 5 erreurs
- Le compte étudiant est créé avec l'étudiant, avec un mot de passe provisoire affiché une seule fois.
  « Nouveau mot de passe » (liste des étudiants) crée le compte s'il manque, sinon remplace le mot de
  passe. L'étudiant et son compte sont reliés par l'e-mail

## Limites connues
- Le mot de passe provisoire n'est pas obligatoirement changé à la première connexion
- Un étudiant ou un exemplaire ne peut être ni modifié ni supprimé
- Sur téléphone, les tableaux des étudiants et des emprunts défilent vers la droite
- Les couvertures cherchées avec l'ISBN demandent Internet
- Aucun test automatique pour les images (garder l'ancienne si on n'en envoie pas)
- Nouvel emprunt : pas de message clair quand aucun exemplaire n'est disponible
