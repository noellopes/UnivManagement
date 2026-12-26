using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;

namespace UnivManagement.Models.AcademicManagement;

public class InscrCourse
{

    public int InscrCourseId { get; set; }

    // Relação N:1 com Enrollment
    [Display(Name = "Matrícula")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Selecione uma matrícula válida.")]
    public int EnrollmentId { get; set; }

    public Enrollment Enrollment { get; set; } = null!;

    // Relação N:1 com SchoolCalendar
    [Display(Name = "Calendário Escolar")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um calendário escolar válido.")]
    public int SchoolCalendarId { get; set; }

    public SchoolCalendar SchoolCalendar { get; set; } = null!;

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [Range(1, 10, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Ano do Curso")]
    public int YearCourse { get; set; } = 1;

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data da Inscrição")]
    public DateOnly DateInscr { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Propina Paga")]
    public bool FeePaid { get; set; } = false;

    [Display(Name = "Estado da Inscrição")]
    public InscrCourseState StateInscrCourse { get; set; } = InscrCourseState.Pendente;

    [Display(Name = "Tipo de Inscrição")]
    public InscrCourseType TypeInscrCourse { get; set; } = InscrCourseType.Inicial;

    // Relação 1:N com InscUC
    public ICollection<InscrUC> InscUCs { get; set; } = new List<InscrUC>();


}


public enum InscrCourseState
{
    [Display(Name = "Pendente")]
    Pendente = 1,

    [Display(Name = "Ativa")]
    Ativa = 2,

    [Display(Name = "Cancelada")]
    Cancelada = 3,

    [Display(Name = "Cancelada (Incumprimento)")]
    CanceladaPorIncumprimento = 4,

    [Display(Name = "Concluída")]
    Concluida = 5,

    [Display(Name = "Suspensa")]
    Suspensa = 6,

    [Display(Name = "Aguarda Renovação")]
    AguardaRenovacao = 7
}


public enum InscrCourseType
{
    [Display(Name = "Inscrição Inicial")]
    Inicial = 1,

    [Display(Name = "Renovação")]
    Renovacao = 2
}
