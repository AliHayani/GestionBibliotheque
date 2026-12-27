using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionBibliotheque.Controllers;

public class EtudiantsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EtudiantsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET : /Etudiants
    public IActionResult Index()
    {
        return View(_context.Etudiants.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList());
    }

    // GET : /Etudiants/Ajouter
    [HttpGet]
    public IActionResult Ajouter()
    {
        return View();
    }

    // POST : /Etudiants/Ajouter
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ajouter([Bind("Nom,Prenom,Email")] Etudiant etudiant)
    {
        if (_context.Etudiants.Any(e => e.Email == etudiant.Email))
        {
            ModelState.AddModelError("Email", "Un étudiant avec cet e-mail existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(etudiant);
        }

        _context.Etudiants.Add(etudiant);
        _context.SaveChanges();

        TempData["Message"] = "L'étudiant a été ajouté.";
        return RedirectToAction("Index");
    }
}
