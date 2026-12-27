using System.ComponentModel.DataAnnotations;

namespace GestionBibliotheque.Models;

public class Etudiant
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le prénom ne doit pas dépasser 50 caractères.")]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'e-mail n'est pas valide.")]
    [StringLength(100, ErrorMessage = "L'e-mail ne doit pas dépasser 100 caractères.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;
}
