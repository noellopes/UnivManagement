using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UnivManagement.Models.AcademicManagement;

namespace UnivManagement.Models
{
    public class CarteiraDigital
    {
        public int CarteiraDigitalId { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O saldo não pode ser negativo.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Saldo { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

       
        public int? FuncionarioId { get; set; }
        public Funcionario? Funcionario { get; set; }

        public int? DocenteId { get; set; }
        public Docente? Docente { get; set; }

        public int? StudentId { get; set; }
        public Student? Student { get; set; }

        public int? ConvidadoId { get; set; }
        public Convidado? Convidado { get; set; }
    }
}
