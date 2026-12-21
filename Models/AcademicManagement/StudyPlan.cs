using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnivManagement.Data;

namespace UnivManagement.Models.AcademicManagement;

/// <summary>
/// Study plan model class from Academic Management domain.
/// </summary>
public class StudyPlan {
    public int StudyPlanId { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [RegularExpression(@"^[A-Za-z0-9]{1,6}$", ErrorMessage = "O {0} deve conter entre 1 e 6 caracteres alfanuméricos.")]
    [Display(Name = "Código")]
    public string Code { get; set; } = string.Empty;

    [Range(0, 500, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "ECTS Total")]
    public int EctsTotal { get; set; }

    [Range(1, 5, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Número de Anos")]
    public int NumYears { get; set; }

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Criação")]
    public DateOnly CreationDate { get; set; }

    [Display(Name = "Início de Vigor")]
    public int StartVigor { get; set; }

    [Display(Name = "Fim de Vigor")]
    public int EndVigor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "O {0} é obrigatório.")]
    [Display(Name = "Curso")]
    public int CourseId { get; set; }

    public Course? Course { get; set; }
}

public class StudyPlanConfiguration : IEntityTypeConfiguration<StudyPlan> {
    public void Configure(EntityTypeBuilder<StudyPlan> builder) {
        builder.HasIndex(s => s.Code).IsUnique();

        // Deleting a course is prohibited while it has study plans.
        builder.HasOne(s => s.Course)
            .WithMany()
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public static class StudyPlanSeeder {
    public static void Seed(UniversityDbContext db) {
        // No predefined StudyPlan data: plans are created in the UI.
    }
}
