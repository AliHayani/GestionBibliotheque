using System.ComponentModel.DataAnnotations;

namespace GestionBibliotheque.Models;

// Les champs du formulaire de connexion. Ce n'est pas une table.
public class ConnexionViewModel
{
    [Required(ErrorMessage = "L'e-mail est obligatoire.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = string.Empty;
}
