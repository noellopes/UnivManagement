using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models
{
    public class LessonType
    {
        public int LessonTypeId { get; set; }

        [Required(ErrorMessage = "Por favor, indique o {0}.")]
        [StringLength(50, ErrorMessage = "O {0} não pode exceder {1} caracteres.")]
        [Display(Name = "Tipo de Aula")]
        public required string Nome { get; set; }
    }
}

