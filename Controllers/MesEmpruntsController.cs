using GestionBibliotheque.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Controllers;

[Authorize(Roles = Roles.Etudiant)]
public class MesEmpruntsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MesEmpruntsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET : /MesEmprunts (User.Identity.Name est l'e-mail de l'étudiant connecté)
    public IActionResult Index()
    {
        var emprunts = _context.Emprunts
            .Include(e => e.Exemplaire).ThenInclude(x => x!.Livre)
            .Where(e => e.Etudiant!.Email == User.Identity!.Name)
            .OrderBy(e => e.DateRetour != null).ThenBy(e => e.DateLimite)
            .ToList();
        return View(emprunts);
    }
}
