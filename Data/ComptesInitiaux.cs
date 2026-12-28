using Microsoft.AspNetCore.Identity;

namespace GestionBibliotheque.Data;

// Au démarrage : crée les deux rôles et le premier bibliothécaire s'ils n'existent pas.
public static class ComptesInitiaux
{
    private const string Email = "bibliothecaire@example.com";

    public static async Task Creer(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var comptes = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { Roles.Bibliothecaire, Roles.Etudiant })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                await roles.CreateAsync(new IdentityRole(role));
            }
        }

        if ((await comptes.GetUsersInRoleAsync(Roles.Bibliothecaire)).Count > 0)
        {
            return;
        }

        // Le mot de passe vient des « user secrets » du PC : il n'est ni dans le code, ni sur GitHub.
        var motDePasse = app.Configuration["Bibliothecaire:MotDePasse"];
        if (string.IsNullOrEmpty(motDePasse))
        {
            app.Logger.LogWarning("Aucun bibliothécaire. Choisir son mot de passe (voir CLAUDE.md), puis relancer le site.");
            return;
        }

        var bibliothecaire = new IdentityUser { UserName = Email, Email = Email };
        var resultat = await comptes.CreateAsync(bibliothecaire, motDePasse);
        if (!resultat.Succeeded)
        {
            app.Logger.LogWarning("Bibliothécaire non créé : le mot de passe doit avoir 8 caractères minimum.");
            return;
        }

        await comptes.AddToRoleAsync(bibliothecaire, Roles.Bibliothecaire);
    }
}
