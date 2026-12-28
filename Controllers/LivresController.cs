using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Controllers;

[Authorize]
public class LivresController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly string _dossierImages;

    public LivresController(ApplicationDbContext context, IWebHostEnvironment environnement)
    {
        _context = context;
        _dossierImages = Path.Combine(environnement.WebRootPath, "images", "couvertures");
    }

    // GET : /Livres ou /Livres?recherche=physique
    public IActionResult Index(string? recherche)
    {
        var livres = _context.Livres.AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            recherche = recherche.Trim();
            livres = livres.Where(l => l.Titre.Contains(recherche) || l.Auteur.Contains(recherche) || l.Isbn.Contains(recherche));
        }

        ViewData["Recherche"] = recherche;
        return View(livres.OrderBy(l => l.Titre).ToList());
    }

    // GET : /Livres/Ajouter (affiche le formulaire vide)
    [Authorize(Roles = Roles.Bibliothecaire)]
    [HttpGet]
    public IActionResult Ajouter()
    {
        return View();
    }

    // POST : /Livres/Ajouter (reçoit le formulaire rempli)
    [Authorize(Roles = Roles.Bibliothecaire)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ajouter([Bind("Titre,Auteur,Isbn,Categorie,Annee")] Livre livre, IFormFile? fichier)
    {
        VerifierImage(fichier);

        if (_context.Livres.Any(l => l.Isbn == livre.Isbn))
        {
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(livre);
        }

        livre.Image = EnregistrerImage(fichier);
        _context.Livres.Add(livre);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            SupprimerImage(livre.Image);
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
            return View(livre);
        }

        TempData["Message"] = "Le livre a été ajouté.";
        return RedirectToAction("Index");
    }

    // GET : /Livres/Modifier/5 (affiche le formulaire déjà rempli)
    [Authorize(Roles = Roles.Bibliothecaire)]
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
    [Authorize(Roles = Roles.Bibliothecaire)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Modifier([Bind("Id,Titre,Auteur,Isbn,Categorie,Annee")] Livre livre, IFormFile? fichier)
    {
        // AsNoTracking : on lit seulement l'ancien livre, sans le préparer pour un enregistrement.
        var ancien = _context.Livres.AsNoTracking().FirstOrDefault(l => l.Id == livre.Id);
        if (ancien == null)
        {
            return NotFound();
        }

        livre.Image = ancien.Image;
        VerifierImage(fichier);

        // Un AUTRE livre ne doit pas avoir le même ISBN.
        if (_context.Livres.Any(l => l.Isbn == livre.Isbn && l.Id != livre.Id))
        {
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(livre);
        }

        // Sans nouveau fichier, on garde l'ancienne image.
        livre.Image = EnregistrerImage(fichier) ?? ancien.Image;
        _context.Livres.Update(livre);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            if (livre.Image != ancien.Image)
            {
                SupprimerImage(livre.Image);
                livre.Image = ancien.Image;
            }
            ModelState.AddModelError("Isbn", "Un livre avec cet ISBN existe déjà.");
            return View(livre);
        }

        if (livre.Image != ancien.Image)
        {
            SupprimerImage(ancien.Image);
        }

        TempData["Message"] = "Le livre a été modifié.";
        return RedirectToAction("Index");
    }

    // GET : /Livres/Supprimer/5 (demande une confirmation)
    [Authorize(Roles = Roles.Bibliothecaire)]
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
    [Authorize(Roles = Roles.Bibliothecaire)]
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

        SupprimerImage(livre.Image);
        TempData["Message"] = "Le livre a été supprimé.";
        return RedirectToAction("Index");
    }

    // L'image est facultative : sans fichier, il n'y a rien à vérifier.
    private void VerifierImage(IFormFile? fichier)
    {
        if (fichier == null)
        {
            return;
        }

        string[] extensions = [".jpg", ".jpeg", ".png", ".webp"];
        if (!extensions.Contains(Path.GetExtension(fichier.FileName).ToLowerInvariant()))
        {
            ModelState.AddModelError("Image", "L'image doit être au format JPG, PNG ou WEBP.");
        }
        else if (fichier.Length == 0 || fichier.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("Image", "L'image ne doit pas être vide ni dépasser 2 Mo.");
        }
    }

    // Copie l'image dans wwwroot et renvoie son nouveau nom.
    private string? EnregistrerImage(IFormFile? fichier)
    {
        if (fichier == null)
        {
            return null;
        }

        // Un nom unique, pour ne jamais écraser l'image d'un autre livre.
        var nom = Guid.NewGuid() + Path.GetExtension(fichier.FileName).ToLowerInvariant();
        Directory.CreateDirectory(_dossierImages);
        using var flux = System.IO.File.Create(Path.Combine(_dossierImages, nom));
        fichier.CopyTo(flux);
        return nom;
    }

    private void SupprimerImage(string? nom)
    {
        if (nom != null && Directory.Exists(_dossierImages))
        {
            System.IO.File.Delete(Path.Combine(_dossierImages, nom));
        }
    }
}
