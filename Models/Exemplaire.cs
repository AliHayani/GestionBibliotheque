using System.ComponentModel.DataAnnotations;

namespace GestionBibliotheque.Models;

// Une copie réelle d'un livre, posée sur l'étagère.
public class Exemplaire
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code est obligatoire.")]
    [StringLength(20, ErrorMessage = "Le code ne doit pas dépasser 20 caractères.")]
    public string Code { get; set; } = string.Empty;

    public int LivreId { get; set; }
    public Livre? Livre { get; set; }
}
