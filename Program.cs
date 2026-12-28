using GestionBibliotheque.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (valeur, champ) => $"La valeur « {valeur} » n'est pas valide pour {champ}."));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Les comptes et les rôles (Identity). Règle simple : 8 caractères minimum.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    // Le nom du compte est l'e-mail, déjà vérifié par le formulaire.
    options.User.AllowedUserNameCharacters = "";
})
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Compte/Connexion";
    options.AccessDeniedPath = "/Compte/Refuse";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
// Pour les images ajoutées pendant que le site tourne : MapStaticAssets connaît seulement les fichiers présents à la compilation.
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // Qui es-tu ?
app.UseAuthorization();  // As-tu le droit ?

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


await ComptesInitiaux.Creer(app);

app.Run();
