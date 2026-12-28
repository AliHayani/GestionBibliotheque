using System.Diagnostics;
using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionBibliotheque.Controllers;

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
        ViewBag.NbEnCours = _context.Emprunts.Count(e => e.DateRetour == null);
        return View(_context.Livres.OrderByDescending(l => l.Id).Take(8).ToList());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
