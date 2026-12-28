using GestionBibliotheque.Controllers;
using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Tests;

// Chaque test suit 3 étapes : je prépare, j'agis, je vérifie.
public class EmpruntsTests
{
    private readonly ApplicationDbContext _context;
    private readonly EmpruntsController _controller;

    // xUnit exécute ce constructeur avant chaque test : la base est toujours neuve.
    public EmpruntsTests()
    {
        // Une base en mémoire : la vraie base n'est jamais touchée.
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);

        // Un étudiant et 4 copies du même livre.
        _context.Etudiants.Add(new Etudiant { Id = 1, Nom = "Alami", Prenom = "Sara", Email = "sara@example.com" });
        _context.Livres.Add(new Livre { Id = 1, Titre = "Clean Code", Auteur = "Martin", Isbn = "9780132350884", Categorie = Categorie.Informatique, Annee = 2008 });
        for (var i = 1; i <= 4; i++)
        {
            _context.Exemplaires.Add(new Exemplaire { Id = i, Code = "EX-" + i, LivreId = 1 });
        }
        _context.SaveChanges();

        _controller = new EmpruntsController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new TempDataVide())
        };
    }

    [Fact]
    public void LeDernierJour_PasEnRetard()
    {
        Assert.False(new Emprunt { DateLimite = DateTime.Today }.EnRetard);
    }

    [Fact]
    public void LeLendemain_EnRetard()
    {
        Assert.True(new Emprunt { DateLimite = DateTime.Today.AddDays(-1) }.EnRetard);
    }

    [Fact]
    public void LivreRendu_JamaisEnRetard()
    {
        var emprunt = new Emprunt { DateLimite = DateTime.Today.AddDays(-10), DateRetour = DateTime.Today };

        Assert.False(emprunt.EnRetard);
    }

    [Fact]
    public void NouvelEmprunt_DateLimiteDans14Jours()
    {
        Emprunter(exemplaireId: 1);

        Assert.Equal(DateTime.Today.AddDays(14), _context.Emprunts.Single().DateLimite);
    }

    [Fact]
    public void QuatriemeLivre_Refuse()
    {
        Emprunter(1);
        Emprunter(2);
        Emprunter(3);

        Emprunter(4);

        Assert.Equal(3, _context.Emprunts.Count());
    }

    [Fact]
    public void EtudiantEnRetard_Refuse()
    {
        AjouterEmprunt(dateLimite: DateTime.Today.AddDays(-1));

        Emprunter(2);

        Assert.Equal(1, _context.Emprunts.Count());
    }

    [Fact]
    public void ExemplaireDejaEmprunte_Refuse()
    {
        Emprunter(1);

        Emprunter(1);

        Assert.Equal(1, _context.Emprunts.Count());
    }

    [Fact]
    public void Prolongation_Ajoute7JoursUneSeuleFois()
    {
        var emprunt = AjouterEmprunt(dateLimite: DateTime.Today);

        _controller.Prolonger(emprunt.Id);
        _controller.Prolonger(emprunt.Id);

        Assert.Equal(DateTime.Today.AddDays(7), emprunt.DateLimite);
    }

    [Fact]
    public void LivreRendu_PeutEtreEmprunteANouveau()
    {
        // 4 fois la même copie : un livre rendu ne compte plus dans la limite de 3.
        for (var i = 1; i <= 4; i++)
        {
            Emprunter(1);
            _controller.Retourner(_context.Emprunts.OrderBy(e => e.Id).Last().Id);
        }

        Assert.Equal(4, _context.Emprunts.Count());
    }

    [Fact]
    public void EnRetardOuRendu_PasDeProlongation()
    {
        Assert.False(new Emprunt { DateLimite = DateTime.Today.AddDays(-1) }.PeutProlonger);
        Assert.False(new Emprunt { DateLimite = DateTime.Today, DateRetour = DateTime.Today }.PeutProlonger);
    }

    [Fact]
    public void DeuxiemeRetour_GardeLaPremiereDate()
    {
        var hier = DateTime.Today.AddDays(-1);
        var emprunt = AjouterEmprunt(dateLimite: DateTime.Today);
        emprunt.DateRetour = hier;
        _context.SaveChanges();

        _controller.Retourner(emprunt.Id);

        Assert.Equal(hier, emprunt.DateRetour);
    }

    // Comme le bouton « Enregistrer » de la page Nouvel emprunt.
    private void Emprunter(int exemplaireId)
    {
        _controller.ModelState.Clear();
        _controller.Ajouter(new Emprunt { EtudiantId = 1, ExemplaireId = exemplaireId });
    }

    // Écrit directement dans la base, pour choisir la date limite.
    private Emprunt AjouterEmprunt(DateTime dateLimite)
    {
        var emprunt = new Emprunt { EtudiantId = 1, ExemplaireId = 1, DateEmprunt = dateLimite.AddDays(-14), DateLimite = dateLimite };
        _context.Emprunts.Add(emprunt);
        _context.SaveChanges();
        return emprunt;
    }

    // Le contrôleur écrit un message dans TempData : ici, on ne le garde pas.
    private class TempDataVide : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
