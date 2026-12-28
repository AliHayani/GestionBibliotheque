using System.Security.Cryptography;
using GestionBibliotheque.Data;
using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Controllers;

[Authorize(Roles = Roles.Bibliothecaire)]
public class EtudiantsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public EtudiantsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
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
    public async Task<IActionResult> Ajouter([Bind("Nom,Prenom,Email")] Etudiant etudiant)
    {
        if (_context.Etudiants.Any(e => e.Email == etudiant.Email) || _context.Users.Any(u => u.Email == etudiant.Email))
        {
            ModelState.AddModelError("Email", "Cet e-mail est déjà utilisé.");
        }

        if (!ModelState.IsValid)
        {
            return View(etudiant);
        }

        _context.Etudiants.Add(etudiant);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Deux envois en même temps : l'index unique de la base refuse le deuxième.
            ModelState.AddModelError("Email", "Un étudiant avec cet e-mail existe déjà.");
            return View(etudiant);
        }

        TempData["Message"] = "L'étudiant a été ajouté. " + await DonnerMotDePasse(etudiant.Email);
        return RedirectToAction("Index");
    }

    // POST : /Etudiants/NouveauMotDePasse/5 (mot de passe oublié, ou étudiant sans compte)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NouveauMotDePasse(int id)
    {
        var etudiant = _context.Etudiants.Find(id);
        if (etudiant == null)
        {
            return NotFound();
        }

        TempData["Message"] = await DonnerMotDePasse(etudiant.Email);
        return RedirectToAction("Index");
    }

    // Crée le compte s'il n'existe pas, sinon remplace son mot de passe.
    // Renvoie le texte à afficher une seule fois : la base garde seulement le mot de passe haché.
    private async Task<string> DonnerMotDePasse(string email)
    {
        // Sans 0/O ni 1/l/I, faciles à confondre.
        var motDePasse = RandomNumberGenerator.GetString("abcdefghijkmnpqrstuvwxyz23456789", 10);

        var compte = await _userManager.FindByEmailAsync(email);
        if (compte == null)
        {
            compte = new IdentityUser { UserName = email, Email = email };
            Verifier(await _userManager.CreateAsync(compte, motDePasse));
        }
        else
        {
            Verifier(await _userManager.RemovePasswordAsync(compte));
            Verifier(await _userManager.AddPasswordAsync(compte, motDePasse));
            Verifier(await _userManager.SetLockoutEndDateAsync(compte, null));
        }

        if (!await _userManager.IsInRoleAsync(compte, Roles.Etudiant))
        {
            Verifier(await _userManager.AddToRoleAsync(compte, Roles.Etudiant));
        }

        return $"Mot de passe provisoire de {email} : {motDePasse} (à noter, il ne sera plus affiché)";
    }

    private static void Verifier(IdentityResult resultat)
    {
        if (!resultat.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", resultat.Errors.Select(e => e.Description)));
        }
    }
}
