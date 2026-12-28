using System.ComponentModel.DataAnnotations;

namespace GestionBibliotheque.Models;

public class Emprunt
{
    public const int DureeEnJours = 14;
    public const int MaxEmprunts = 3;
    public const int ProlongationEnJours = 7;

    public int Id { get; set; }

    [Required(ErrorMessage = "L'étudiant est obligatoire.")]
    [Display(Name = "Étudiant")]
    public int? EtudiantId { get; set; }
    public Etudiant? Etudiant { get; set; }

    [Required(ErrorMessage = "L'exemplaire est obligatoire.")]
    [Display(Name = "Exemplaire")]
    public int? ExemplaireId { get; set; }
    public Exemplaire? Exemplaire { get; set; }

    public DateTime DateEmprunt { get; set; }
    public DateTime DateLimite { get; set; }

    // Vide tant que le livre n'est pas rendu.
    public DateTime? DateRetour { get; set; }

    // Vrai si l'emprunt a déjà été prolongé.
    public bool Prolonge { get; set; }

    // Calculé à chaque affichage, pas enregistré dans la base.
    public bool EnRetard => DateRetour == null && DateTime.Today > DateLimite;

    // Une seule prolongation, si le livre n'est ni rendu ni en retard.
    public bool PeutProlonger => DateRetour == null && !Prolonge && !EnRetard;
}
