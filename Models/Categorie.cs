using System.ComponentModel.DataAnnotations;

namespace GestionBibliotheque.Models;

// La base enregistre le numéro : ajouter les nouvelles catégories à la fin, avec un nouveau numéro.
public enum Categorie
{
    Informatique = 1,
    [Display(Name = "Mathématiques")]
    Mathematiques = 2,
    Physique = 3,
    Gestion = 4,
    Langues = 5,
    Autre = 6
}
