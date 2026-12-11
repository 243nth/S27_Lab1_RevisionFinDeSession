using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        [StringLength(64,MinimumLength =4,ErrorMessage = "NameLength")]// n'oublie pas de mettre ton error message qui te sert de clé dans ton Fichier ressource.
        [DisplayName("Name")]
       [Required(ErrorMessage = "NameRequired")]
        public string Name { get; set; }

        [StringLength(1024,MinimumLength =10,ErrorMessage ="CommentsLength")]
        [DisplayName("Comments")]
       [Required(ErrorMessage = "NameRequired")]
        public string Comments { get; set; }


        [DisplayName("CompletionDate")]
        
        public DateTime? CompletionDate { get; set; }

        public int ProjectId { get; set; }
        [DisplayName("Project")]//Toujours mettre le display name pour la traduction...
        public Project ?Project { get; set; }// NOTE D'EXAMEN : le "?" sur les propriétés de navigation
                                             //
                                             // Avec <Nullable>enable</Nullable> (.csproj), une propriété de type référence
                                             // SANS "?" est considérée OBLIGATOIRE par la validation MVC (comme un [Required]).
                                             //
                                             // Problème : le formulaire envoie seulement ProjectId (int), jamais l'objet
                                             // Project complet. Project reste null -> "The Project field is required"
                                             // -> ModelState.IsValid == false -> rien n'est enregistré, et aucune erreur
                                             // visible si le résumé est en mode ModelOnly.
                                             //
                                             // Solution : mettre "?" sur les propriétés de navigation (EF les charge lui-même
                                             // avec Include, le formulaire ne les remplit jamais).
                                             //     public int ProjectId { get; set; }      // clé étrangère : envoyée par le formulaire
                                             //     public Project? Project { get; set; }   // navigation : nullable
                                             //     public List<MyTask>? myTasks { get; set; }
                                             //
                                             // Alternative sans toucher au modèle, dans le POST avant le if :
                                             //     ModelState.Remove("Project");
                                             //
                                             // Aucune migration nécessaire : le "?" ne change pas la base de données.
                                             //
                                             // DÉBOGAGE : si le bouton Créer "ne fait rien", mettre
                                             //     <div asp-validation-summary="All"> dans la vue pour voir l'erreur,
                                             // ou un point d'arrêt dans le POST et inspecter ModelState.
    }
}
