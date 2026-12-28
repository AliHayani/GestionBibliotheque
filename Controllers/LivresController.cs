using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Controllers;

public class LivresController : Controller
{
    private readonly ApplicationDbContext _context;

    public LivresController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET : /Livres ou /Livres?recherche=physique
    public IActionResult Index(string? recherche)
    {
        var livres = _context.Livres.AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            recherche = recherche.Trim();
            livres = livres.Where(l => l.Titre.Contains(recherche) || l.Auteur.Contains(recherche));
        }

        ViewData["Recherche"] = recherche;
        return View(livres.OrderBy(l => l.Titre).ToList());
    }

    // GET : /Livres/Ajouter (affiche le formulaire vide)
    [HttpGet]
    public IActionResult Ajouter()
    {
        return View();
    }

    // POST : /Livres/Ajouter (reçoit le formulaire rempli)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ajouter([Bind("Titre,Auteur,Isbn,Categorie,Annee")] Livre livre)
    {
        if (_context.Livres.Any(l => l.Isbn == livre.Isbn))
        {
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(livre);
        }

        _context.Livres.Add(livre);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
            return View(livre);
        }

        TempData["Message"] = "Le livre a été ajouté.";
        return RedirectToAction("Index");
    }

    // GET : /Livres/Modifier/5 (affiche le formulaire déjà rempli)
    [HttpGet]
    public IActionResult Modifier(int id)
    {
        var livre = _context.Livres.Find(id);
        if (livre == null)
        {
            return NotFound();
        }

        return View(livre);
    }

    // POST : /Livres/Modifier/5 (enregistre les changements)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Modifier(Livre livre)
    {
        if (!_context.Livres.Any(l => l.Id == livre.Id))
        {
            return NotFound();
        }

        // Un AUTRE livre ne doit pas avoir le même ISBN.
        if (_context.Livres.Any(l => l.Isbn == livre.Isbn && l.Id != livre.Id))
        {
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(livre);
        }

        _context.Livres.Update(livre);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
            return View(livre);
        }

        TempData["Message"] = "Le livre a été modifié.";
        return RedirectToAction("Index");
    }

    // GET : /Livres/Supprimer/5 (demande une confirmation)
    [HttpGet]
    public IActionResult Supprimer(int id)
    {
        var livre = _context.Livres.Find(id);
        if (livre == null)
        {
            return NotFound();
        }

        return View(livre);
    }

    // POST : /Livres/Supprimer/5 (supprime vraiment)
    // Le nom C# est différent car deux méthodes ne peuvent pas avoir le même nom et les mêmes paramètres.
    [HttpPost]
    [ActionName("Supprimer")]
    [ValidateAntiForgeryToken]
    public IActionResult SupprimerConfirme(int id)
    {
        var livre = _context.Livres.Find(id);
        if (livre == null)
        {
            // Double-clic : le livre est déjà supprimé, on revient à la liste.
            return RedirectToAction("Index");
        }

        // On garde l'historique : un livre déjà emprunté ne peut pas être supprimé.
        if (_context.Emprunts.Any(e => e.Exemplaire!.LivreId == id))
        {
            TempData["Erreur"] = "Ce livre a déjà été emprunté : il ne peut pas être supprimé.";
            return RedirectToAction("Index");
        }

        _context.Livres.Remove(livre);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Le livre vient d'être supprimé ou emprunté par une autre demande.
            TempData["Erreur"] = "Ce livre vient d'être supprimé ou emprunté.";
            return RedirectToAction("Index");
        }

        TempData["Message"] = "Le livre a été supprimé.";
        return RedirectToAction("Index");
    }
}
