using GestionBibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionBibliotheque.Controllers;

public class CompteController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    public CompteController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    // GET : /Compte/Connexion
    [HttpGet]
    public IActionResult Connexion()
    {
        return View();
    }

    // POST : /Compte/Connexion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Connexion(ConnexionViewModel modele, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        // lockoutOnFailure : après 5 erreurs, le compte est bloqué 5 minutes.
        var resultat = await _signInManager.PasswordSignInAsync(
            modele.Email, modele.MotDePasse, isPersistent: false, lockoutOnFailure: true);

        if (!resultat.Succeeded)
        {
            ModelState.AddModelError("", resultat.IsLockedOut
                ? "Trop d'essais. Réessayez dans 5 minutes."
                : "E-mail ou mot de passe incorrect.");
            return View(modele);
        }

        // Retour à la page demandée, seulement si elle est dans notre site.
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Home");
    }

    // POST : /Compte/Deconnexion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deconnexion()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Connexion");
    }

    // GET : /Compte/MotDePasse
    [Authorize]
    [HttpGet]
    public IActionResult MotDePasse()
    {
        return View();
    }

    // POST : /Compte/MotDePasse
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MotDePasse(MotDePasseViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        var compte = await _userManager.GetUserAsync(User);
        if (compte == null)
        {
            return RedirectToAction("Connexion");
        }

        var resultat = await _userManager.ChangePasswordAsync(compte, modele.Ancien, modele.Nouveau);
        if (!resultat.Succeeded)
        {
            ModelState.AddModelError("Ancien", "L'ancien mot de passe est incorrect.");
            return View(modele);
        }

        // Garde l'utilisateur connecté avec son nouveau mot de passe.
        await _signInManager.RefreshSignInAsync(compte);
        TempData["Message"] = "Votre mot de passe a été changé.";
        return RedirectToAction("MotDePasse");
    }

    // GET : /Compte/Refuse (page réservée à un autre rôle)
    [HttpGet]
    public IActionResult Refuse()
    {
        return View();
    }
}
