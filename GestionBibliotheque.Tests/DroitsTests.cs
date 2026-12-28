using System.Reflection;
using GestionBibliotheque.Controllers;
using GestionBibliotheque.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionBibliotheque.Tests;

// Lit les [Authorize] écrits dans les contrôleurs. CompteController est à part : il sert à se connecter.
public class DroitsTests
{
    private static readonly List<Type> Controleurs = typeof(HomeController).Assembly.GetTypes()
        .Where(t => t.IsSubclassOf(typeof(Controller)) && t != typeof(CompteController)).ToList();

    [Fact]
    public void SansConnexion_AucunePage()
    {
        Assert.All(Controleurs, c => Assert.NotNull(c.GetCustomAttribute<AuthorizeAttribute>()));
    }

    [Fact]
    public void SeulLeBibliothecaire_ModifieLesDonnees()
    {
        // [HttpPost] = une action qui modifie les données.
        var actions = Controleurs.SelectMany(c => c.GetMethods())
            .Where(m => m.GetCustomAttribute<HttpPostAttribute>() != null).ToList();

        Assert.NotEmpty(actions);
        // Le rôle est écrit au-dessus de la méthode ou de son contrôleur.
        Assert.All(actions, m => Assert.Contains(Roles.Bibliothecaire,
            m.GetCustomAttributes<AuthorizeAttribute>().Concat(m.DeclaringType!.GetCustomAttributes<AuthorizeAttribute>())
                .Select(a => a.Roles)));
    }
}
