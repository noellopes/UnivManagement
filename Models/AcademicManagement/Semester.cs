using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement
{
    /// <summary>
    /// Semester model class from Academic Management domain.
    /// </summary>
    public class Semester : IValidatableObject
    {
        public int SemesterId { get; set; }

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [Range(1, 4, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
        [Display(Name = "Número do Semestre")]
        public int? OrderNum { get; set; }

        /* ---------- DATAS DO SEMESTRE ---------- */

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Início do Semestre")]
        public DateOnly? StartSemester { get; set; }

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Fim do Semestre")]
        public DateOnly? EndSemester { get; set; }

        /* ---------- ÉPOCA NORMAL / FREQUÊNCIAS e Recurso Normal ---------- */

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Início da Época Normal / Frequências e Exames")]
        public DateOnly? StartFreqExam { get; set; }

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fim da Época Normal / Frequências e Exames")]
        public DateOnly? EndFreqExam { get; set; }

        /* ---------- ÉPOCA DE RECURSO ---------- */

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Início da Época de Recurso")]
        public DateOnly? StartResitExam { get; set; }

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fim da Época de Recurso")]
        public DateOnly? EndResitExam { get; set; }

        /* ---------- CHAVE ESTRANGEIRA E NAVEGAÇÃO ---------- */

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [Display(Name = "Calendário Escolar")]
        public int? SchoolCalendarId { get; set; }

        public SchoolCalendar? SchoolCalendar { get; set; }

        /* ---------- VALIDAÇÕES DE DATAS ---------- */
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartSemester.HasValue && EndSemester.HasValue && EndSemester <= StartSemester)
            {
                yield return new ValidationResult(
                    "A data de fim do semestre deve ser posterior à data de início.",
                    new[] { nameof(EndSemester) });
            }

            if (StartFreqExam.HasValue && EndFreqExam.HasValue && EndFreqExam < StartFreqExam)
            {
                yield return new ValidationResult(
                    "O fim da época normal não pode ser anterior ao início.",
                    new[] { nameof(EndFreqExam) });
            }

            if (StartResitExam.HasValue && EndResitExam.HasValue && EndResitExam < StartResitExam)
            {
                yield return new ValidationResult(
                    "O fim da época de recurso não pode ser anterior ao início.",
                    new[] { nameof(EndResitExam) });
            }

            if (StartFreqExam.HasValue && StartSemester.HasValue && StartFreqExam < StartSemester)
            {
                yield return new ValidationResult(
                    "A época normal não pode começar antes do início do semestre.",
                    new[] { nameof(StartFreqExam) });
            }

            if (StartResitExam.HasValue && EndFreqExam.HasValue && StartResitExam <= EndFreqExam)
            {
                yield return new ValidationResult(
                    "A época de recurso deve começar após o fim da época normal.",
                    new[] { nameof(StartResitExam) });
            }
        }
    }
}
