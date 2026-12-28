using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Controllers;

[Authorize]
public class ExemplairesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExemplairesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET : /Exemplaires?livreId=5 (les copies d'un livre et le formulaire d'ajout)
    [HttpGet]
    public IActionResult Index(int livreId)
    {
        return AfficherPage(new Exemplaire { LivreId = livreId });
    }

    // POST : /Exemplaires/Ajouter
    [Authorize(Roles = Roles.Bibliothecaire)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ajouter([Bind("Code,LivreId")] Exemplaire exemplaire)
    {
        if (_context.Exemplaires.Any(e => e.Code == exemplaire.Code))
        {
            ModelState.AddModelError("Code", "Un exemplaire avec ce code existe déjà.");
        }

        if (!ModelState.IsValid || !_context.Livres.Any(l => l.Id == exemplaire.LivreId))
        {
            return AfficherPage(exemplaire);
        }

        _context.Exemplaires.Add(exemplaire);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            ModelState.AddModelError("Code", "Un exemplaire avec ce code existe déjà.");
            return AfficherPage(exemplaire);
        }

        TempData["Message"] = "L'exemplaire a été ajouté.";
        return RedirectToAction("Index", new { livreId = exemplaire.LivreId });
    }

    private IActionResult AfficherPage(Exemplaire exemplaire)
    {
        var livre = _context.Livres.Find(exemplaire.LivreId);
        if (livre == null)
        {
            return NotFound();
        }

        ViewBag.Livre = livre;
        ViewBag.Exemplaires = _context.Exemplaires
            .Where(e => e.LivreId == livre.Id).OrderBy(e => e.Code).ToList();
        ViewBag.IdsEmpruntes = _context.Emprunts
            .Where(e => e.DateRetour == null && e.Exemplaire!.LivreId == livre.Id)
            .Select(e => e.ExemplaireId).ToList();
        return View("Index", exemplaire);
    }
}
