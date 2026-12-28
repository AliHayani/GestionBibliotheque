using System.Diagnostics;
using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionBibliotheque.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET : / (les vrais nombres et les derniers livres ajoutés)
    public IActionResult Index()
    {
        ViewBag.NbLivres = _context.Livres.Count();
        ViewBag.NbEtudiants = _context.Etudiants.Count();

        // L'étudiant voit seulement le nombre de ses livres à rendre.
        var nonRendus = _context.Emprunts.Where(e => e.DateRetour == null);
        if (User.IsInRole(Roles.Etudiant))
        {
            nonRendus = nonRendus.Where(e => e.Etudiant!.Email == User.Identity!.Name);
        }

        ViewBag.NbEnCours = nonRendus.Count();
        return View(_context.Livres.OrderByDescending(l => l.Id).Take(8).ToList());
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
