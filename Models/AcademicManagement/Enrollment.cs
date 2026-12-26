using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement
{
    public class Enrollment
    {


        public int EnrollmentId { get; set; }

        [Required(ErrorMessage = "A data de matrícula é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Matrícula")]
        public DateOnly? DateInscr { get; set; }
            = DateOnly.FromDateTime(DateTime.Today);

        [DataType(DataType.Date)]
        [Display(Name = "Data de Conclusão")]
        public DateOnly? DateGrad { get; set; }

        [Range(0, 500, ErrorMessage = "Os ECTS devem estar entre 0 e 500.")]
        [Display(Name = "Total de ECTS")]
        public int SumECTS { get; set; } = 0;

        [Display(Name = "Estado da Matrícula")]
        public EnrollmentState StateEnrollment { get; set; }
            = EnrollmentState.Ativa;

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um estudante válido.")]
        [Display(Name = "Estudante")]
        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um plano de estudos válido.")]
        [Display(Name = "Plano de Estudos")]
        public int StudyPlanId { get; set; }

        public StudyPlan StudyPlan { get; set; } = null!;

        public ICollection<InscrCourse> InscrCourses { get; set; }
            = new List<InscrCourse>();
    }

    public enum EnrollmentState
    {
        [Display(Name = "Ativa")]
        Ativa = 1,

        [Display(Name = "Suspensa")]
        Suspensa = 2,

        [Display(Name = "Concluída")]
        Concluida = 3,

        [Display(Name = "Cancelada")]
        Cancelada = 4,

        [Display(Name = "Desistente")]
        Desistente = 5,

        [Display(Name = "Aguarda Renovação")]
        AguardaRenovação = 6,

        [Display(Name = "Pendente")]
        Pendente = 7
    }
}
