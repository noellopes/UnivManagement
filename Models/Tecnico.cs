using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnivManagement.Models
{
    public class Tecnico
    {
        [Key]
        public int TecnicoId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome não pode exceder 200 caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Introduza um endereço de email válido.")]
        [StringLength(150)]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [Phone(ErrorMessage = "Introduza um número de telefone válido.")]
        [StringLength(20, ErrorMessage = "O telefone não pode exceder 20 caracteres.")]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        [Required(ErrorMessage = "O departamento é obrigatório.")]
        [Display(Name = "Departamento")]
        public int DepartamentoId { get; set; }

        [ForeignKey(nameof(DepartamentoId))]
        public Departamento? Departamento { get; set; }

        // Relação 1 -> * com AvaliacaoBolsa (Avaliacao no Diagrama de Classes)
        public ICollection<AvaliacaoBolsa> Avaliacoes { get; set; } = new List<AvaliacaoBolsa>();

        // ============================================================
        // MÉTODOS DO DIAGRAMA DE CLASSES
        // ============================================================

        // + avaliarCandidatura(): Avaliacao
        public AvaliacaoBolsa AvaliarCandidatura(
            int candidaturaBolsaId,
            string resultado,
            string parecer,
            string? observacoes = null)
        {
            if (string.IsNullOrWhiteSpace(parecer))
                throw new ArgumentException("A fundamentação do parecer é obrigatória.", nameof(parecer));

            var avaliacao = new AvaliacaoBolsa
            {
                CandidaturaBolsaId = candidaturaBolsaId,
                TecnicoId = this.TecnicoId,
                DataAvaliacao = DateTime.Now,
                Resultado = resultado,
                Parecer = parecer,
                Observacoes = observacoes
            };

            avaliacao.Registar();
            Avaliacoes.Add(avaliacao);
            return avaliacao;
        }

        // + validarDocumento(): void
        public void ValidarDocumento(int documentoId, bool valido, string? motivoRejeicao = null)
        {
            if (!valido && string.IsNullOrWhiteSpace(motivoRejeicao))
                throw new ArgumentException("Indique o motivo quando um documento é inválido.", nameof(motivoRejeicao));
        }

        // + alterarEstadoCandidatura(): void
        public void AlterarEstadoCandidatura(int candidaturaBolsaId, string novoEstado)
        {
            if (string.IsNullOrWhiteSpace(novoEstado))
                throw new ArgumentException("O novo estado da candidatura é obrigatório.", nameof(novoEstado));

            var avaliacao = Avaliacoes.FirstOrDefault(a => a.CandidaturaBolsaId == candidaturaBolsaId);
            if (avaliacao == null)
                throw new InvalidOperationException($"Não existe nenhuma candidatura #{candidaturaBolsaId} associada a este técnico.");

            avaliacao.Resultado = novoEstado;
            avaliacao.DataAvaliacao = DateTime.Now;
        }

        // + consultarCandidaturas(): list
        public List<AvaliacaoBolsa> ConsultarCandidaturas()
        {
            return Avaliacoes
                .OrderByDescending(a => a.DataAvaliacao)
                .ToList();
        }
    }
}