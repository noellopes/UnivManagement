using Microsoft.AspNetCore.Identity;
using UnivManagement.Models;

namespace UnivManagement.Data
{
    public static class SeedData
    {
        public static void Initialize(UniversityDbContext context)
        {
            // Garante que a base de dados está criada
            context.Database.EnsureCreated();

            // 1. Criar Estudantes (caso não existam)
            if (!context.Estudantes.Any())
            {
                var passwordHasher = new PasswordHasher<Estudante>();

                var aluno1 = new Estudante
                {
                    Nome = "Ana Martins",
                    Email = "ana.martins@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Estudante a Tempo Inteiro"
                };
                aluno1.Password = passwordHasher.HashPassword(aluno1, "Password123!");

                var aluno2 = new Estudante
                {
                    Nome = "Carlos Pereira",
                    Email = "carlos.pereira@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Trabalhador-Estudante"
                };
                aluno2.Password = passwordHasher.HashPassword(aluno2, "Password124!");

                var aluno3 = new Estudante
                {
                    Nome = "José Costa",
                    Email = "jose.costa@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Antigo-Estudante"
                };
                aluno3.Password = passwordHasher.HashPassword(aluno3, "Password125!");

                var aluno4 = new Estudante
                {
                    Nome = "Ana Martins",
                    Email = "ana.martins@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Estudante"
                };
                aluno4.Password = passwordHasher.HashPassword(aluno4, "Password126!");

                var aluno5 = new Estudante
                {
                    Nome = "Bruno Silva",
                    Email = "bruno.silva@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Estagiário"
                };
                aluno5.Password = passwordHasher.HashPassword(aluno5, "Password127!");

                var aluno6 = new Estudante
                {
                    Nome = "Carla Ferreira",
                    Email = "carla.ferreira@univ.pt",
                    Curso = "Sistemas de Informação",
                    SituacaoProfissional = "Estudante"
                };
                aluno6.Password = passwordHasher.HashPassword(aluno6, "Password128!");

                var aluno7 = new Estudante
                {
                    Nome = "Diogo Almeida",
                    Email = "diogo.almeida@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Antigo-Estudante"
                };
                aluno7.Password = passwordHasher.HashPassword(aluno7, "Password129!");

                var aluno8 = new Estudante
                {
                    Nome = "Elena Costa",
                    Email = "elena.costa@univ.pt",
                    Curso = "Ciência de Dados",
                    SituacaoProfissional = "Estudante"
                };
                aluno8.Password = passwordHasher.HashPassword(aluno8, "Password130!");

                var aluno9 = new Estudante
                {
                    Nome = "Francisco Sousa",
                    Email = "francisco.sousa@univ.pt",
                    Curso = "Engenharia de Redes e Sistemas Informáticos",
                    SituacaoProfissional = "Estagiário"
                };
                aluno9.Password = passwordHasher.HashPassword(aluno9, "Password131!");

                var aluno10 = new Estudante
                {
                    Nome = "Gabriela Pereira",
                    Email = "gabriela.pereira@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Estudante"
                };
                aluno10.Password = passwordHasher.HashPassword(aluno10, "Password132!");

                var aluno11 = new Estudante
                {
                    Nome = "Henrique Oliveira",
                    Email = "henrique.oliveira@univ.pt",
                    Curso = "Sistemas de Informação",
                    SituacaoProfissional = "Antigo-Estudante"
                };
                aluno11.Password = passwordHasher.HashPassword(aluno11, "Password133!");

                var aluno12 = new Estudante
                {
                    Nome = "Inês Rodrigues",
                    Email = "ines.rodrigues@univ.pt",
                    Curso = "Ciência de Dados",
                    SituacaoProfissional = "Estudante"
                };
                aluno12.Password = passwordHasher.HashPassword(aluno12, "Password134!");

                var aluno13 = new Estudante
                {
                    Nome = "João Carvalho",
                    Email = "joao.carvalho@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Estagiário"
                };
                aluno13.Password = passwordHasher.HashPassword(aluno13, "Password135!");

                var aluno14 = new Estudante
                {
                    Nome = "Lara Mendes",
                    Email = "lara.mendes@univ.pt",
                    Curso = "Engenharia de Redes e Sistemas Informáticos",
                    SituacaoProfissional = "Estudante"
                };
                aluno14.Password = passwordHasher.HashPassword(aluno14, "Password136!");

                var aluno15 = new Estudante
                {
                    Nome = "Miguel Gomes",
                    Email = "miguel.gomes@univ.pt",
                    Curso = "Engenharia Informática",
                    SituacaoProfissional = "Antigo-Estudante"
                };
                aluno15.Password = passwordHasher.HashPassword(aluno15, "Password137!");

                var aluno16 = new Estudante
                {
                    Nome = "Nádia Ribeiro",
                    Email = "nadia.ribeiro@univ.pt",
                    Curso = "Sistemas de Informação",
                    SituacaoProfissional = "Estudante"
                };
                aluno16.Password = passwordHasher.HashPassword(aluno16, "Password138!");

                var aluno17 = new Estudante
                {
                    Nome = "Otávio Lopes",
                    Email = "otavio.lopes@univ.pt",
                    Curso = "Ciência de Dados",
                    SituacaoProfissional = "Estagiário"
                };
                aluno17.Password = passwordHasher.HashPassword(aluno17, "Password139!");

                context.Estudantes.AddRange(aluno1, aluno2, aluno3, aluno4, aluno5, aluno6, aluno7, aluno8, aluno9, aluno10, aluno11, aluno12, aluno13, aluno14, aluno15, aluno16, aluno17);
                context.SaveChanges();
            }

            // 2. Criar Empresas (caso não existam)
            if (!context.Empresas.Any())
            {
                context.Empresas.AddRange(
                    new Empresa { Nome = "Tech Corp Portugal" },
                    new Empresa { Nome = "Inovação e Redes SA" }
                );
                context.SaveChanges();
            }

            // 3. Criar Áreas (caso não existam)
            if (!context.Areas.Any())
            {
                context.Areas.AddRange(
                    new Area { Nome = "Desenvolvimento de Software" },
                    new Area { Nome = "Redes e Infraestruturas" }
                );
                context.SaveChanges();
            }

            // 4. Criar as 5 Ofertas (caso não existam)
            if (!context.Ofertas.Any())
            {
                var empresaId = context.Empresas.FirstOrDefault()?.IdEmpresa ?? 1;
                var areaId = context.Areas.FirstOrDefault()?.IdArea ?? 1;

                context.Ofertas.AddRange(
                    new Oferta
                    {
                        IdEmpresa = empresaId,
                        IdArea = areaId,
                        Titulo = "Estágio Desenvolvimento Web ASP.NET",
                        Descricao = "Estágio curricular na área de tecnologias Microsoft.",
                        Tipo = "Estágio Curricular",
                        Localizacao = "Remoto",
                        Requisitos = "C# .NET, SQL Server, MVC",
                        Remuneracao = 850.00,
                        DataLimite = DateTime.Today.AddDays(30),
                        Estado = "Aberta"
                    },
                    new Oferta
                    {
                        IdEmpresa = empresaId,
                        IdArea = areaId,
                        Titulo = "Estágio Engenharia de Redes",
                        Descricao = "Apoio na configuração de infraestruturas de rede.",
                        Tipo = "Estágio Profissional",
                        Localizacao = "Lisboa",
                        Requisitos = "CCNA, Cisco Packet Tracer, OSPF",
                        Remuneracao = 900.00,
                        DataLimite = DateTime.Today.AddDays(25),
                        Estado = "Aberta"
                    },
                    new Oferta
                    {
                        IdEmpresa = empresaId,
                        IdArea = areaId,
                        Titulo = "Desenvolvimento de Aplicação Mobile Kotlin",
                        Descricao = "Criação de soluções móveis nativas e com Jetpack Compose.",
                        Tipo = "Estágio Curricular",
                        Localizacao = "Porto",
                        Requisitos = "Kotlin, Android Studio, APIs REST",
                        Remuneracao = 800.00,
                        DataLimite = DateTime.Today.AddDays(20),
                        Estado = "Aberta"
                    },
                    new Oferta
                    {
                        IdEmpresa = empresaId,
                        IdArea = areaId,
                        Titulo = "Administração de Sistemas e Bases de Dados",
                        Descricao = "Gestão de instâncias SQL Server e otimização de consultas.",
                        Tipo = "Part-Time",
                        Localizacao = "Coimbra",
                        Requisitos = "SQL Server, T-SQL, Indexação",
                        Remuneracao = 950.00,
                        DataLimite = DateTime.Today.AddDays(15),
                        Estado = "Aberta"
                    },
                    new Oferta
                    {
                        IdEmpresa = empresaId,
                        IdArea = areaId,
                        Titulo = "Programação de Sistemas Embutidos com Arduino",
                        Descricao = "Desenvolvimento de firmware e integração com sensores IoT.",
                        Tipo = "Estágio Curricular",
                        Localizacao = "Guarda",
                        Requisitos = "C/C++, Arduino, Eletrónica básica",
                        Remuneracao = 750.00,
                        DataLimite = DateTime.Today.AddDays(40),
                        Estado = "Aberta"
                    }
                );
                context.SaveChanges();
            }

            // 5. Criar Candidatura iniciais (caso não exista)
            if (!context.Candidaturas.Any())
            {
                var ofertas = context.Ofertas.Take(5).ToList();
                var alunos = context.Estudantes.Take(12).ToList();

                if (ofertas.Count > 0 && alunos.Count > 0)
                {
                    context.Candidaturas.AddRange(
                        new Candidatura
                        {
                            IdAluno = alunos[0].IdAluno,
                            IdOferta = ofertas[0 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today,
                            Estado = "Submetida",
                            Curriculo = "CV_Ana_Martins.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[1 % alunos.Count].IdAluno,
                            IdOferta = ofertas[1 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(30),
                            Estado = "Pendente",
                            Curriculo = "CV_Bruno_Silva.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[2 % alunos.Count].IdAluno,
                            IdOferta = ofertas[2 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(60),
                            Estado = "Pendente",
                            Curriculo = "CV_Carla_Ferreira.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[3 % alunos.Count].IdAluno,
                            IdOferta = ofertas[3 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(-15),
                            Estado = "Submetida",
                            Curriculo = "CV_Diogo_Almeida.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[4 % alunos.Count].IdAluno,
                            IdOferta = ofertas[4 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(-20),
                            Estado = "Submetida",
                            Curriculo = "CV_Elena_Costa.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[5 % alunos.Count].IdAluno,
                            IdOferta = ofertas[0 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(15),
                            Estado = "Pendente",
                            Curriculo = "CV_Francisco_Sousa.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[6 % alunos.Count].IdAluno,
                            IdOferta = ofertas[1 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(12),
                            Estado = "Pendente",
                            Curriculo = "CV_Gabriela_Pereira.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[7 % alunos.Count].IdAluno,
                            IdOferta = ofertas[2 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(-7),
                            Estado = "Submetida",
                            Curriculo = "CV_Henrique_Oliveira.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[8 % alunos.Count].IdAluno,
                            IdOferta = ofertas[4 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(-30),
                            Estado = "Submetida",
                            Curriculo = "CV_Ines_Rodrigues.pdf"
                        },
                        new Candidatura
                        {
                            IdAluno = alunos[9 % alunos.Count].IdAluno,
                            IdOferta = ofertas[3 % ofertas.Count].IdOferta,
                            DataCandidatura = DateTime.Today.AddDays(45),
                            Estado = "Pendente",
                            Curriculo = "CV_Joao_Carvalho.pdf"
                        }
                    );
                    context.SaveChanges();
                }
            }

            // 5. Criar Carreiras iniciais (caso não exista)
            if (!context.Carreiras.Any())
            {
                var alunos = context.Estudantes
                    .OrderBy(e => e.IdAluno)
                    .Take(10)
                    .ToList();

                if (alunos.Count >= 10)
                {
                    var carreiras = new List<Carreira>
                    {
                        new Carreira
                        {
                            IdAluno = alunos[0].IdAluno,
                            CargoAtual = "Junior .NET Developer",
                            EmpresaAtual = "TechNova Soluções",
                            Competencias = "C#, ASP.NET Core, Entity Framework, SQL Server",
                            Certificacoes = "Microsoft Certified: Azure Fundamentals"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[1].IdAluno,
                            CargoAtual = "Network Support Technician",
                            EmpresaAtual = "NetGuard Telecom",
                            Competencias = "TCP/IP, OSPF, ACLs, Cisco Packet Tracer, Linux",
                            Certificacoes = "Cisco CCNA"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[2].IdAluno,
                            CargoAtual = "Android Mobile Developer",
                            EmpresaAtual = "AppCraft Studio",
                            Competencias = "Kotlin, Jetpack Compose, REST APIs, Git",
                            Certificacoes = "Associate Android Developer"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[3].IdAluno,
                            CargoAtual = "Database Administrator",
                            EmpresaAtual = "DataCore Systems",
                            Competencias = "SQL Server, PostgreSQL, T-SQL, Backup & Tuning",
                            Certificacoes = "Microsoft Certified: Azure Database Administrator"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[4].IdAluno,
                            CargoAtual = "Embedded Systems Engineer",
                            EmpresaAtual = "IoTForge Labs",
                            Competencias = "C, C++, ESP32, Arduino, I2C/SPI, RTOS",
                            Certificacoes = "ARM Accredited Engineer"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[5].IdAluno,
                            CargoAtual = "Full-Stack Web Developer",
                            EmpresaAtual = "WebPulse Digital",
                            Competencias = "C#, ASP.NET Core MVC, JavaScript, HTML5, CSS3",
                            Certificacoes = "Meta Front-End Developer"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[6].IdAluno,
                            CargoAtual = "Junior Data Analyst",
                            EmpresaAtual = "InsightMetric",
                            Competencias = "Python, SQL, Power BI, Pandas, Estatística",
                            Certificacoes = "Google Data Analytics"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[7].IdAluno,
                            CargoAtual = "QA & Test Automation Engineer",
                            EmpresaAtual = "QualiSoft",
                            Competencias = "xUnit, Selenium, Playwright, CI/CD, GitHub Actions",
                            Certificacoes = "ISTQB Certified Tester Foundation Level"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[8].IdAluno,
                            CargoAtual = "Cloud & DevOps Trainee",
                            EmpresaAtual = "CloudScale Iberia",
                            Competencias = "Docker, Linux, Bash, Git, Azure DevOps",
                            Certificacoes = "AWS Certified Cloud Practitioner"
                        },
                        new Carreira
                        {
                            IdAluno = alunos[9].IdAluno,
                            CargoAtual = "Software Engineer",
                            EmpresaAtual = "Inovatech Sistemas",
                            Competencias = "C#, Java, UML, Scrum, Arquitetura em Camadas",
                            Certificacoes = "Professional Scrum Master I"
                        }
                    };

                    context.Carreiras.AddRange(carreiras);
                    context.SaveChanges();
                }
            }
        }
    }
}
