# GestionBibliotheque

Application web de gestion des emprunts de livres d'une bibliothèque universitaire.
Projet scolaire (4e année, EMSI), fait seul. **Date limite : lundi 4 janvier 2027.**
Le but est que l'étudiant sache expliquer tout le code au professeur.

## Façon de travailler
- Répondre en français simple. Code et interface en français, style Bootstrap par défaut.
- Visual Studio est en anglais : donner les noms de menus en anglais.
- N'utiliser que ce qui est vu en cours (MVC, EF Core Code First, injection de dépendances,
  Identity). Garder le code court et facile à expliquer.
- Un seul projet MVC, le contrôleur utilise directement le `DbContext`. Pas de Repository,
  sauf si le professeur l'exige (question à lui poser).

## Structure
- `Models/` : `Livre`, `Categorie` (enum), `Exemplaire`, `Etudiant`, `Emprunt`
- `Data/ApplicationDbContext.cs` : tables, index uniques, règles de suppression
- `Controllers/` : `Livres`, `Exemplaires`, `Etudiants`, `Emprunts`, `Home`
- `Views/` : pages Razor ; `Livres/_ChampsLivre.cshtml` est partagée par Ajouter et Modifier
- `Migrations/` : `InitialCreate`, `AjoutEmprunts`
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

## Tester
Aucun test automatique. Vérifier avec `dotnet build`, puis à la main : ajouter un livre,
un exemplaire et un étudiant, faire un emprunt, puis enregistrer le retour.

## Variables d'environnement
Aucune n'est obligatoire.
- `ASPNETCORE_ENVIRONMENT` : déjà définie dans `Properties/launchSettings.json`
- `ConnectionStrings__DefaultConnection` : facultative, remplace la connexion à la base

## Fait
- Livres : ajouter, modifier, supprimer, rechercher (ISBN unique)
- Exemplaires et étudiants : liste et ajout
- Emprunts : enregistrement, date limite à 14 jours, retour, affichage du retard
- Un livre déjà emprunté ne peut pas être supprimé

## En cours
Entraînement à l'oral : les emprunts sont vus (clés, retard, retour, suppression). Revoir
le retard, puis GET et POST. Ensuite, commencer le point 1 ci-dessous.

## À faire, dans l'ordre
1. 3 livres maximum, blocage en cas de retard, une prolongation de 7 jours (si pas en retard)
2. Page « Retards », exemplaires perdus ou abîmés (clôture l'emprunt)
3. Identity avec deux rôles : bibliothécaire et étudiant (consultation seulement, « Mes
   emprunts »). Le bibliothécaire crée les comptes avec un mot de passe provisoire ;
   « Changer mon mot de passe » toujours visible. Premier bibliothécaire créé au démarrage,
   sans écrire son mot de passe dans le code.
4. Quelques tests des règles d'emprunt

Hors projet : réservations, amendes, e-mails.

## Limites connues
- Pas de connexion : n'importe qui peut tout modifier
- Un étudiant ou un exemplaire ne peut être ni modifié ni supprimé
- Sur téléphone, le tableau des livres dépasse à droite
- Nouvel emprunt : pas de message clair quand aucun exemplaire n'est disponible
