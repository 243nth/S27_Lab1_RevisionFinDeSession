using RevisionFinDeSession.Models;
using System.ComponentModel;

namespace RevisionFinDeSession.ViewModels
{
    public class ProjectVM
    {
        public Project Project { get; set; }

        [DisplayName("NbCompletedTasks")]
        public int ?NbCompletedTasks { get; set; }
        [DisplayName("NbUncompletedTasks")]
        public int ?NbUncompletedTasks { get; set; }
    }
}
