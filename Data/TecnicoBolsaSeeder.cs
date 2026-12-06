using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;

namespace UnivManagement.Data
{
    public static class TecnicoBolsaSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<UniversityDbContext>();

            // 1. Garantir que existem departamentos na base de dados
            if (!await context.Departamentos.AnyAsync())
            {
                var departamentos = new List<Departamento>
                {
                    new() { Nome = "Serviços de Ação Social", Ativo = true, DataCriacao = DateTime.Now.AddMonths(-12) },
                    new() { Nome = "Divisão de Bolsas e Apoios Sociais", Ativo = true, DataCriacao = DateTime.Now.AddMonths(-10) },
                    new() { Nome = "Gabinete de Apoio ao Estudante", Ativo = true, DataCriacao = DateTime.Now.AddMonths(-8) },
                    new() { Nome = "Serviços Académicos e Financeiros", Ativo = true, DataCriacao = DateTime.Now.AddMonths(-6) }
                };

                context.Departamentos.AddRange(departamentos);
                await context.SaveChangesAsync();
            }

            var deptIds = await context.Departamentos
                .Select(d => d.DepartamentoId)
                .ToListAsync();

            if (!deptIds.Any()) return;

            // 2. Criar 15 Técnicos caso ainda não existam pelo menos 15
            var existingCount = await context.Tecnicos.CountAsync();
            if (existingCount < 15)
            {
                var dadosTecnicos = new List<(string Nome, string Email, string Telefone)>
                {
                    ("Ana Beatriz Ferreira", "ana.ferreira@ipg.pt", "912345601"),
                    ("Bruno Miguel Santos", "bruno.santos@ipg.pt", "912345602"),
                    ("Carla Sofia Almeida", "carla.almeida@ipg.pt", "912345603"),
                    ("Diogo Alexandre Costa", "diogo.costa@ipg.pt", "912345604"),
                    ("Eduarda Catarina Rodrigues", "eduarda.rodrigues@ipg.pt", "912345605"),
                    ("Filipe Manuel Oliveira", "filipe.oliveira@ipg.pt", "912345606"),
                    ("Gabriela Inês Martins", "gabriela.martins@ipg.pt", "912345607"),
                    ("Hugo Daniel Pereira", "hugo.pereira@ipg.pt", "912345608"),
                    ("Inês Margarida Sousa", "ines.sousa@ipg.pt", "912345609"),
                    ("João Pedro Carvalho", "joao.carvalho@ipg.pt", "912345610"),
                    ("Kátia Vanessa Gomes", "katia.gomes@ipg.pt", "912345611"),
                    ("Luís Filipe Ribeiro", "luis.ribeiro@ipg.pt", "912345612"),
                    ("Mariana Teresa Lopes", "mariana.lopes@ipg.pt", "912345613"),
                    ("Nuno Ricardo Fernandes", "nuno.fernandes@ipg.pt", "912345614"),
                    ("Patrícia Helena Marques", "patricia.marques@ipg.pt", "912345615")
                };

                var novosTecnicos = new List<Tecnico>();
                for (int i = existingCount; i < dadosTecnicos.Count; i++)
                {
                    var item = dadosTecnicos[i];
                    novosTecnicos.Add(new Tecnico
                    {
                        Nome = item.Nome,
                        Email = item.Email,
                        Telefone = item.Telefone,
                        DepartamentoId = deptIds[i % deptIds.Count]
                    });
                }

                context.Tecnicos.AddRange(novosTecnicos);
                await context.SaveChangesAsync();
            }

            // 3. Preencher avaliações e operações do diagrama de classes para cada técnico
            var todosTecnicos = await context.Tecnicos
                .Include(t => t.Avaliacoes)
                .OrderBy(t => t.TecnicoId)
                .ToListAsync();

            int candidaturaSeq = 1001;
            int documentoSeq = 5001;

            foreach (var tecnico in todosTecnicos)
            {
                if (tecnico.Avaliacoes.Any())
                {
                    candidaturaSeq += 3;
                    continue;
                }

                // Caso 1: Documentos validados + Candidatura Aprovada (usa métodos UML do Técnico)
                tecnico.ValidarDocumento(documentoSeq++, true);
                var avAprovada = tecnico.AvaliarCandidatura(
                    candidaturaBolsaId: candidaturaSeq++,
                    resultado: "Aprovado",
                    parecer: "Documentação comprovativa validada (IRS, comprovativo de matrícula e morada). O estudante cumpre todos os critérios legais de elegibilidade socioeconómica.",
                    observacoes: "Processo completo e conforme o regulamento de bolsas de estudo."
                );
                avAprovada.DataAvaliacao = DateTime.Now.AddDays(-5).AddHours(tecnico.TecnicoId % 8);
                context.AvaliacaoBolsas.Add(avAprovada);

                // Caso 2: Candidatura Rejeitada com fundamentação
                tecnico.ValidarDocumento(documentoSeq++, false, "Declaração de IRS ilegível / incompleta.");
                var avRejeitada = tecnico.AvaliarCandidatura(
                    candidaturaBolsaId: candidaturaSeq++,
                    resultado: "Rejeitado",
                    parecer: "Rendimento per capita do agregado familiar ultrapassa o limiar máximo estabelecido no regulamento de atribuição de bolsas.",
                    observacoes: "Notificado o estudante para eventual audiência de interessados."
                );
                avRejeitada.DataAvaliacao = DateTime.Now.AddDays(-2).AddHours(tecnico.TecnicoId % 6);
                context.AvaliacaoBolsas.Add(avRejeitada);

                // Caso 3: Candidatura Em Análise (testa alterarEstadoCandidatura)
                var idEmAnalise = candidaturaSeq++;
                var avAnalise = tecnico.AvaliarCandidatura(
                    candidaturaBolsaId: idEmAnalise,
                    resultado: "Pendente",
                    parecer: "Aguarda confirmação complementar do comprovativo de aproveitamento escolar do ano letivo anterior.",
                    observacoes: "Prazo de 5 dias úteis concedido ao candidato."
                );
                tecnico.AlterarEstadoCandidatura(idEmAnalise, "Em Análise");
                avAnalise.DataAvaliacao = DateTime.Now.AddHours(-(tecnico.TecnicoId % 12));
                context.AvaliacaoBolsas.Add(avAnalise);
            }

            await context.SaveChangesAsync();
        }
    }
}