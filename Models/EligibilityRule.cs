using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models
{
    // Condition a student has to meet to ask for a catalog service
    public enum EligibilityRule
    {
        None = 0,

        [Display(Name = "All courses completed")]
        AllCoursesCompleted = 1
    }
}
