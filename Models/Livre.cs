using System.ComponentModel.DataAnnotations;

namespace GestionBibliotheque.Models;

public class Livre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(200, ErrorMessage = "Le titre ne doit pas dépasser 200 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'auteur est obligatoire.")]
    [StringLength(100, ErrorMessage = "L'auteur ne doit pas dépasser 100 caractères.")]
    public string Auteur { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'ISBN est obligatoire.")]
    [RegularExpression(@"^(\d{9}[\dX]|\d{13})$", ErrorMessage = "L'ISBN doit contenir 10 ou 13 chiffres, sans tirets.")]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    [Display(Name = "Catégorie")]
    public Categorie? Categorie { get; set; }

    [Required(ErrorMessage = "L'année est obligatoire.")]
    [Range(1450, 2100, ErrorMessage = "L'année doit être entre 1450 et 2100.")]
    [Display(Name = "Année")]
    public int? Annee { get; set; }

    // Le nom du fichier seulement : l'image est dans wwwroot/images/couvertures.
    [StringLength(100)]
    [Display(Name = "Image de couverture (facultative)")]
    public string? Image { get; set; }
}