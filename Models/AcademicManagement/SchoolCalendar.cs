using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement;

/// <summary>
/// SchoolCalendar model class from Academic Management domain.
/// </summary>
public class SchoolCalendar : IValidatableObject
{
    public int SchoolCalendarId { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(50, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Código do Calendário")]
    public required string Code { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [Range(1, 4, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Total de Semestres")]
    public int? TotalSemesters { get; set; }

    /* ---------- DATAS DO CALENDÁRIO ---------- */

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Início do Calendário")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Fim do Calendário")]
    public DateOnly? EndDate { get; set; }

    /* ---------- ÉPOCA ESPECIAL DE EXAMES ---------- */

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Início dos Exames Especiais")]
    public DateOnly? StartSpecialExam { get; set; }

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Fim dos Exames Especiais")]
    public DateOnly? EndSpecialExam { get; set; }

    /* ---------- PERÍODO DE INSCRIÇÕES ---------- */

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Início das Inscrições")]
    public DateOnly? StartInscrPeriod { get; set; }

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Fim das Inscrições")]
    public DateOnly? EndInscrPeriod { get; set; }

    /* ---------- CHAVE ESTRANGEIRA E PROPRIEDADE DE NAVEGAÇÃO ---------- */

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [Display(Name = "Ano Letivo")]
    public int? AcademicYearId { get; set; }

    public AcademicYear? AcademicYear { get; set; }



    /* ---------- VALIDAÇÕES DE DATAS ---------- */
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "A data de fim do calendário deve ser posterior à data de início.",
                new[] { nameof(EndDate) });
        }

        if (StartSpecialExam.HasValue && EndSpecialExam.HasValue && EndSpecialExam < StartSpecialExam)
        {
            yield return new ValidationResult(
                "A data de fim dos exames especiais não pode ser anterior à data de início.",
                new[] { nameof(EndSpecialExam) });
        }

        if (StartInscrPeriod.HasValue && EndInscrPeriod.HasValue && EndInscrPeriod < StartInscrPeriod)
        {
            yield return new ValidationResult(
                "A data de fim das inscrições não pode ser anterior à data de início.",
                new[] { nameof(EndInscrPeriod) });
        }

        // Exames especiais antes do inicio do calendario não pode ser,
        // mas podem decorrer até 45 dias após o fim (início do ano letivo seguinte)
        if (StartDate.HasValue && StartSpecialExam.HasValue && StartSpecialExam < StartDate)
        {
            yield return new ValidationResult(
                "O início dos exames especiais não pode ser anterior ao início do calendário.",
                new[] { nameof(StartSpecialExam) });
        }

        if (EndDate.HasValue && EndSpecialExam.HasValue && EndSpecialExam > EndDate.Value.AddDays(45))
        {
            yield return new ValidationResult(
                "O fim dos exames especiais não pode ultrapassar 45 dias após o fim do calendário.",
                new[] { nameof(EndSpecialExam) });
        }
    }
}