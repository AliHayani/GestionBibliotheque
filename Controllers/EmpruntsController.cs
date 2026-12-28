using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Controllers;

[Authorize(Roles = Roles.Bibliothecaire)]
public class EmpruntsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmpruntsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET : /Emprunts (les livres non rendus d'abord, le plus urgent en premier)
    // /Emprunts?retard=true : seulement les emprunts en retard
    public IActionResult Index(bool retard = false)
    {
        var emprunts = _context.Emprunts
            .Include(e => e.Etudiant)
            .Include(e => e.Exemplaire).ThenInclude(x => x!.Livre)
            .AsQueryable();

        if (retard)
        {
            emprunts = emprunts.Where(e => e.DateRetour == null && DateTime.Today > e.DateLimite);
        }

        ViewData["Retard"] = retard;
        return View(emprunts.OrderBy(e => e.DateRetour != null).ThenBy(e => e.DateLimite).ToList());
    }

    // GET : /Emprunts/Ajouter
    [HttpGet]
    public IActionResult Ajouter()
    {
        RemplirListes();
        return View();
    }

    // POST : /Emprunts/Ajouter
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ajouter([Bind("EtudiantId,ExemplaireId")] Emprunt emprunt)
    {
        if (emprunt.EtudiantId != null && !_context.Etudiants.Any(e => e.Id == emprunt.EtudiantId))
        {
            ModelState.AddModelError("EtudiantId", "Cet étudiant n'existe pas.");
        }

        // Les livres que cet étudiant n'a pas encore rendus.
        var nonRendus = _context.Emprunts
            .Where(e => e.EtudiantId == emprunt.EtudiantId && e.DateRetour == null)
            .ToList();

        if (nonRendus.Any(e => e.EnRetard))
        {
            ModelState.AddModelError("EtudiantId", "Cet étudiant a un livre en retard : il doit d'abord le rendre.");
        }
        else if (nonRendus.Count >= Emprunt.MaxEmprunts)
        {
            ModelState.AddModelError("EtudiantId", $"Cet étudiant a déjà {Emprunt.MaxEmprunts} livres empruntés.");
        }

        if (emprunt.ExemplaireId != null && !ExemplairesDisponibles().Any(e => e.Id == emprunt.ExemplaireId))
        {
            ModelState.AddModelError("ExemplaireId", "Cet exemplaire n'est pas disponible.");
        }

        if (!ModelState.IsValid)
        {
            RemplirListes();
            return View(emprunt);
        }

        emprunt.DateEmprunt = DateTime.Today;
        emprunt.DateLimite = DateTime.Today.AddDays(Emprunt.DureeEnJours);
        _context.Emprunts.Add(emprunt);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            ModelState.AddModelError("ExemplaireId", "Cet exemplaire n'est pas disponible.");
            RemplirListes();
            return View(emprunt);
        }

        TempData["Message"] = "L'emprunt a été enregistré.";
        return RedirectToAction("Index");
    }

    // POST : /Emprunts/Retourner/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Retourner(int id)
    {
        var emprunt = _context.Emprunts.Find(id);
        if (emprunt == null)
        {
            return NotFound();
        }

        // Ne pas changer la date si le livre est déjà rendu.
        if (emprunt.DateRetour == null)
        {
            emprunt.DateRetour = DateTime.Today;
            _context.SaveChanges();
        }

        TempData["Message"] = "Le retour a été enregistré.";
        return RedirectToAction("Index");
    }

    // POST : /Emprunts/Prolonger/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Prolonger(int id)
    {
        var emprunt = _context.Emprunts.Find(id);
        if (emprunt == null)
        {
            return NotFound();
        }

        if (!emprunt.PeutProlonger)
        {
            TempData["Erreur"] = "Cet emprunt ne peut pas être prolongé.";
            return RedirectToAction("Index");
        }

        emprunt.DateLimite = emprunt.DateLimite.AddDays(Emprunt.ProlongationEnJours);
        emprunt.Prolonge = true;
        _context.SaveChanges();

        TempData["Message"] = $"L'emprunt est prolongé jusqu'au {emprunt.DateLimite:dd/MM/yyyy}.";
        return RedirectToAction("Index");
    }

    // Disponible = aucun emprunt non rendu.
    private IQueryable<Exemplaire> ExemplairesDisponibles()
    {
        return _context.Exemplaires
            .Where(x => !_context.Emprunts.Any(e => e.ExemplaireId == x.Id && e.DateRetour == null));
    }

    private void RemplirListes()
    {
        ViewBag.Etudiants = _context.Etudiants.OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
            .Select(e => new SelectListItem(e.Nom + " " + e.Prenom + " (" + e.Email + ")", e.Id.ToString())).ToList();
        ViewBag.Exemplaires = ExemplairesDisponibles().OrderBy(x => x.Livre!.Titre).ThenBy(x => x.Code)
            .Select(x => new SelectListItem(x.Livre!.Titre + " (" + x.Code + ")", x.Id.ToString())).ToList();
    }
}
