using System.ComponentModel.DataAnnotations;

namespace App.Domain.Core.ObjValues {
    public enum SubjectPhase : short {
        [Display(Name = "未着手")]
        NotStarted = 0,

        [Display(Name = "進行中")]
        InProgress = 1,

        [Display(Name = "完了")]
        Completed = 2
    }
}
