using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }

        public List<MyTask> ?myTasks { get; set; }// // NOTE D'EXAMEN : le "?" sur les propriétés de navigation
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
