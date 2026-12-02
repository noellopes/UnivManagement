using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Models.AccommodationManagement;


namespace UnivManagement.Models
{
    [Table("ClassSession")]
    public class Session
    {
        public int SessionId { get; set; }

        [Required(ErrorMessage = "Por favor, indique o {0}.")]
        [StringLength(20, ErrorMessage = "O {0} não pode exceder {1} caracteres.")]
        [Display(Name = "Dia da Semana")]
        public DayOfWeek DiaSemana { get; set; }

        [Required(ErrorMessage = "Por favor, indique a {0}.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de Início")]
        public TimeSpan HoraInicio { get; set; }

        [Required(ErrorMessage = "Por favor, indique a {0}.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de Fim")]
        public TimeSpan HoraFim { get; set; }

        [Required(ErrorMessage = "Por favor, selecione o {0}.")]
        [Display(Name = "Tipo de Aula")]
        public int LessonTypeId { get; set; }

        [ForeignKey("LessonTypeId")]
        public LessonType? LessonType { get; set; }

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        [Required(ErrorMessage = "Por favor, selecione a {0}.")]
        [Display(Name = "Sala")]
        public int RoomId { get; set; }

        [ForeignKey("RoomId")]
        public Room? Room { get; set; }

        [Required(ErrorMessage = "Por favor, selecione a {0}.")]
        [Display(Name = "Turma")]
        public int GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group? Group { get; set; }

        [Required(ErrorMessage = "Por favor, selecione o {0}.")]
        [Display(Name = "Curso")]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        [Required(ErrorMessage = "Por favor, selecione o {0}.")]
        [Display(Name = "Ano Letivo")]
        public int AcademicYearId { get; set; }

        [ForeignKey("AcademicYearId")]
        public AcademicYear? AcademicYear { get; set; }

        [Required(ErrorMessage = "Por favor, indique o {0}.")]
        [Range(1, 2, ErrorMessage = "O {0} deve ser 1 ou 2.")]
        [Display(Name = "Semestre")]
        public int Semestre { get; set; } = 1;
    }
}