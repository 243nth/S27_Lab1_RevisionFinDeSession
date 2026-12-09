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

        public List<MyTask> myTasks { get; set; }
    }
}
