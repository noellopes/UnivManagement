using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnivManagement.Models
{
    public enum EstadoTransacao
    {
        [Display(Name = "Pendente")]
        Pendente = 1,
        [Display(Name = "Concluída")]
        Concluida = 2,
        [Display(Name = "Cancelada")]
        Cancelada = 3,
        [Display(Name = "Falhada")]
        Falhada = 4
    }

    public enum TipoTransacao
    {
        [Display(Name = "Carregamento")]
        Carregamento = 1,
        [Display(Name = "Pagamento")]
        Pagamento = 2,
        [Display(Name = "Reembolso")]
        Reembolso = 3
    }

    public class Transacao
    {
        public int TransacaoId { get; set; }

        [Required(ErrorMessage = "O valor da transação é obrigatório.")]
        [Column(TypeName = "decimal(10, 2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Valor (€)")]
        public decimal Valor { get; set; }


        [EnumDataType(typeof(EstadoTransacao), ErrorMessage = "Estado de transação inválido.")]
        [Display(Name = "Estado da Transação")]
        public EstadoTransacao EstadoTransacao { get; set; }

        [Required(ErrorMessage = "O tipo de transação é obrigatório.")]
        [EnumDataType(typeof(TipoTransacao), ErrorMessage = "Tipo de transação inválido.")]
        [Display(Name = "Tipo de Transação")]
        public TipoTransacao TipoTransacao { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        [Display(Name = "Data da Transação")]
        public DateTime DataTransacao { get; private set; } = DateTime.Now;

        public int CarteiraDigitalId { get; set; }
        //public CarteiraDigital? CarteiraDigital { get; set; }

        public int? ReservaRefeicaoId { get; set; }
        //public ReservaRefeicao? ReservaRefeicao { get; set; }
    }
}
