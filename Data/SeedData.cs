using System;
using System.Collections.Generic;
using System.Linq;
using global::UnivManagement.Models;

namespace UnivManagement.Data
{
    public class SeedData
    {
        internal static void Populate(UniversityDbContext? db)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            PopulateDepartamentos(db);
            PopulateDocentes(db);
            PopulateEstadoReservas(db);
        }

        private static void PopulateDepartamentos(UniversityDbContext db)
        {
            if (db.Departamentos.Any()) return;

            var departamentos = new List<Departamento>
            {
                new Departamento
                {
                    Nome = "Informática",
                    Ativo = true,
                    DataCriacao = new DateTime(2020, 9, 1)
                },
                new Departamento
                {
                    Nome = "Matemática",
                    Ativo = true,
                    DataCriacao = new DateTime(2020, 9, 1)
                },
                new Departamento
                {
                    Nome = "Gestão",
                    Ativo = true,
                    DataCriacao = new DateTime(2020, 9, 1)
                }
            };

            db.Departamentos.AddRange(departamentos);
            db.SaveChanges();
        }

        private static void PopulateDocentes(UniversityDbContext db)
        {
            if (db.Docentes.Any()) return;

            var deptInformatica = db.Departamentos.FirstOrDefault(d => d.Nome == "Informática");
            var deptMatematica = db.Departamentos.FirstOrDefault(d => d.Nome == "Matemática");
            var deptGestao = db.Departamentos.FirstOrDefault(d => d.Nome == "Gestão");

            var docentes = new List<Docente>
            {
                new Docente { NumDocente = 101, Nome = "Ana Martins", Nif = "234567891", Email = "ana.martins101@upg.pt", Telefone = "912345671", Ativo = true, DataAdmissao = new DateTime(2021, 9, 15), Morada = "Rua da Universidade, 10", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 102, Nome = "Carlos Ferreira", Nif = "234567892", Email = "carlos.ferreira102@upg.pt", Telefone = "912345672", Ativo = true, DataAdmissao = new DateTime(2022, 2, 1), Morada = "Avenida Central, 45", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 103, Nome = "Sofia Almeida", Nif = "234567893", Email = "sofia.almeida103@upg.pt", Telefone = "912345673", Ativo = true, DataAdmissao = new DateTime(2023, 10, 1), Morada = "Praça do Município, 8", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 104, Nome = "João Silva", Nif = "234567894", Email = "joao.silva104@upg.pt", Telefone = "912345674", Ativo = true, DataAdmissao = new DateTime(2019, 3, 10), Morada = "Rua de Santa Luzia, 12", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 105, Nome = "Mariana Costa", Nif = "234567895", Email = "mariana.costa105@upg.pt", Telefone = "912345675", Ativo = true, DataAdmissao = new DateTime(2020, 9, 14), Morada = "Avenida da Liberdade, 28", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 106, Nome = "Pedro Pereira", Nif = "234567896", Email = "pedro.pereira106@upg.pt", Telefone = "912345676", Ativo = true, DataAdmissao = new DateTime(2021, 10, 4), Morada = "Rua do Comércio, 77", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 107, Nome = "Inês Oliveira", Nif = "234567897", Email = "ines.oliveira107@upg.pt", Telefone = "912345677", Ativo = true, DataAdmissao = new DateTime(2018, 9, 17), Morada = "Alameda dos Estudantes, 5", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 108, Nome = "Tiago Rodrigues", Nif = "234567898", Email = "tiago.rodrigues108@upg.pt", Telefone = "912345678", Ativo = true, DataAdmissao = new DateTime(2022, 9, 12), Morada = "Rua das Flores, 33", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 109, Nome = "Beatriz Sousa", Nif = "234567899", Email = "beatriz.sousa109@upg.pt", Telefone = "912345679", Ativo = true, DataAdmissao = new DateTime(2023, 2, 6), Morada = "Avenida 25 de Abril, 91", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 110, Nome = "Diogo Carvalho", Nif = "234567900", Email = "diogo.carvalho110@upg.pt", Telefone = "912345680", Ativo = false, DataAdmissao = new DateTime(2017, 10, 2), Morada = "Rua do Carmo, 19", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 111, Nome = "Catarina Gomes", Nif = "234567901", Email = "catarina.gomes111@upg.pt", Telefone = "912345681", Ativo = true, DataAdmissao = new DateTime(2020, 2, 17), Morada = "Rua da Universidade, 24", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 112, Nome = "Miguel Lopes", Nif = "234567902", Email = "miguel.lopes112@upg.pt", Telefone = "912345682", Ativo = true, DataAdmissao = new DateTime(2021, 3, 1), Morada = "Avenida Central, 60", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 113, Nome = "Francisca Marques", Nif = "234567903", Email = "francisca.marques113@upg.pt", Telefone = "912345683", Ativo = true, DataAdmissao = new DateTime(2022, 10, 3), Morada = "Praça do Município, 14", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 114, Nome = "Rafael Mendes", Nif = "234567904", Email = "rafael.mendes114@upg.pt", Telefone = "912345684", Ativo = true, DataAdmissao = new DateTime(2023, 9, 11), Morada = "Rua de Santa Luzia, 52", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 115, Nome = "Leonor Nunes", Nif = "234567905", Email = "leonor.nunes115@upg.pt", Telefone = "912345685", Ativo = true, DataAdmissao = new DateTime(2019, 9, 16), Morada = "Avenida da Liberdade, 104", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 116, Nome = "André Ribeiro", Nif = "234567906", Email = "andre.ribeiro116@upg.pt", Telefone = "912345686", Ativo = true, DataAdmissao = new DateTime(2020, 10, 5), Morada = "Rua do Comércio, 18", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 117, Nome = "Rita Teixeira", Nif = "234567907", Email = "rita.teixeira117@upg.pt", Telefone = "912345687", Ativo = true, DataAdmissao = new DateTime(2021, 2, 15), Morada = "Alameda dos Estudantes, 41", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 118, Nome = "Gonçalo Azevedo", Nif = "234567908", Email = "goncalo.azevedo118@upg.pt", Telefone = "912345688", Ativo = true, DataAdmissao = new DateTime(2022, 3, 7), Morada = "Rua das Flores, 67", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 119, Nome = "Matilde Pinto", Nif = "234567909", Email = "matilde.pinto119@upg.pt", Telefone = "912345689", Ativo = true, DataAdmissao = new DateTime(2024, 2, 5), Morada = "Avenida 25 de Abril, 12", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 120, Nome = "Bruno Correia", Nif = "234567910", Email = "bruno.correia120@upg.pt", Telefone = "912345690", Ativo = false, DataAdmissao = new DateTime(2018, 2, 12), Morada = "Rua do Carmo, 83", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 121, Nome = "Helena Castro", Nif = "234567911", Email = "helena.castro121@upg.pt", Telefone = "912345691", Ativo = true, DataAdmissao = new DateTime(2019, 10, 7), Morada = "Rua da Universidade, 102", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 122, Nome = "Duarte Monteiro", Nif = "234567912", Email = "duarte.monteiro122@upg.pt", Telefone = "912345692", Ativo = true, DataAdmissao = new DateTime(2020, 9, 21), Morada = "Avenida Central, 15", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 123, Nome = "Joana Cardoso", Nif = "234567913", Email = "joana.cardoso123@upg.pt", Telefone = "912345693", Ativo = true, DataAdmissao = new DateTime(2021, 9, 20), Morada = "Praça do Município, 29", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 124, Nome = "Luís Rocha", Nif = "234567914", Email = "luis.rocha124@upg.pt", Telefone = "912345694", Ativo = true, DataAdmissao = new DateTime(2022, 2, 14), Morada = "Rua de Santa Luzia, 88", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 125, Nome = "Margarida Neves", Nif = "234567915", Email = "margarida.neves125@upg.pt", Telefone = "912345695", Ativo = true, DataAdmissao = new DateTime(2023, 10, 9), Morada = "Avenida da Liberdade, 54", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 126, Nome = "Eduardo Fonseca", Nif = "234567916", Email = "eduardo.fonseca126@upg.pt", Telefone = "912345696", Ativo = true, DataAdmissao = new DateTime(2018, 10, 1), Morada = "Rua do Comércio, 110", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 127, Nome = "Clara Tavares", Nif = "234567917", Email = "clara.tavares127@upg.pt", Telefone = "912345697", Ativo = true, DataAdmissao = new DateTime(2019, 2, 18), Morada = "Alameda dos Estudantes, 73", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 128, Nome = " Vasco Coelho", Nif = "234567918", Email = "vasco.coelho128@upg.pt", Telefone = "912345698", Ativo = true, DataAdmissao = new DateTime(2020, 3, 2), Morada = "Rua das Flores, 9", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 129, Nome = "Isabel Moreira", Nif = "234567919", Email = "isabel.moreira129@upg.pt", Telefone = "912345699", Ativo = true, DataAdmissao = new DateTime(2021, 10, 11), Morada = "Avenida 25 de Abril, 47", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 130, Nome = "Nuno Antunes", Nif = "234567920", Email = "nuno.antunes130@upg.pt", Telefone = "912345700", Ativo = false, DataAdmissao = new DateTime(2017, 9, 18), Morada = "Rua do Carmo, 36", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 131, Nome = "Sara Baptista", Nif = "234567921", Email = "sara.baptista131@upg.pt", Telefone = "912345701", Ativo = true, DataAdmissao = new DateTime(2022, 9, 19), Morada = "Rua da Universidade, 58", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 132, Nome = "Filipe Lourenço", Nif = "234567922", Email = "filipe.lourenco132@upg.pt", Telefone = "912345702", Ativo = true, DataAdmissao = new DateTime(2023, 2, 13), Morada = "Avenida Central, 92", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 133, Nome = "Teresa Vieira", Nif = "234567923", Email = "teresa.vieira133@upg.pt", Telefone = "912345703", Ativo = true, DataAdmissao = new DateTime(2024, 9, 16), Morada = "Praça do Município, 3", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 134, Nome = "Hugo Simões", Nif = "234567924", Email = "hugo.simoes134@upg.pt", Telefone = "912345704", Ativo = true, DataAdmissao = new DateTime(2018, 3, 5), Morada = "Rua de Santa Luzia, 21", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 135, Nome = "Patrícia Duarte", Nif = "234567925", Email = "patricia.duarte135@upg.pt", Telefone = "912345705", Ativo = true, DataAdmissao = new DateTime(2019, 10, 14), Morada = "Avenida da Liberdade, 76", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 136, Nome = "Rui Machado", Nif = "234567926", Email = "rui.machado136@upg.pt", Telefone = "912345706", Ativo = true, DataAdmissao = new DateTime(2020, 2, 10), Morada = "Rua do Comércio, 49", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 137, Nome = "Vera Esteves", Nif = "234567927", Email = "vera.esteves137@upg.pt", Telefone = "912345707", Ativo = true, DataAdmissao = new DateTime(2021, 9, 27), Morada = "Alameda dos Estudantes, 16", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 138, Nome = "Paulo Matos", Nif = "234567928", Email = "paulo.matos138@upg.pt", Telefone = "912345708", Ativo = true, DataAdmissao = new DateTime(2022, 10, 10), Morada = "Rua das Flores, 105", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 139, Nome = "Cristina Cunha", Nif = "234567929", Email = "cristina.cunha139@upg.pt", Telefone = "912345709", Ativo = true, DataAdmissao = new DateTime(2023, 9, 18), Morada = "Avenida 25 de Abril, 64", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 140, Nome = "Ricardo Faria", Nif = "234567930", Email = "ricardo.faria140@upg.pt", Telefone = "912345710", Ativo = false, DataAdmissao = new DateTime(2017, 2, 20), Morada = "Rua do Carmo, 51", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 141, Nome = "Sandra Brito", Nif = "234567931", Email = "sandra.brito141@upg.pt", Telefone = "912345711", Ativo = true, DataAdmissao = new DateTime(2020, 10, 12), Morada = "Rua da Universidade, 89", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 142, Nome = "Jorge Nogueira", Nif = "234567932", Email = "jorge.nogueira142@upg.pt", Telefone = "912345712", Ativo = true, DataAdmissao = new DateTime(2021, 2, 8), Morada = "Avenida Central, 112", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 143, Nome = "Cláudia Reis", Nif = "234567933", Email = "claudia.reis143@upg.pt", Telefone = "912345713", Ativo = true, DataAdmissao = new DateTime(2022, 3, 14), Morada = "Praça do Município, 22", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 144, Nome = "Vítor Peixoto", Nif = "234567934", Email = "vitor.peixoto144@upg.pt", Telefone = "912345714", Ativo = true, DataAdmissao = new DateTime(2023, 2, 20), Morada = "Rua de Santa Luzia, 67", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 145, Nome = "Marta Tavares", Nif = "234567935", Email = "marta.tavares145@upg.pt", Telefone = "912345715", Ativo = true, DataAdmissao = new DateTime(2024, 10, 7), Morada = "Avenida da Liberdade, 19", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 146, Nome = "Samuel Dias", Nif = "234567936", Email = "samuel.dias146@upg.pt", Telefone = "912345716", Ativo = true, DataAdmissao = new DateTime(2018, 9, 24), Morada = "Rua do Comércio, 94", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 147, Nome = "Lúcia Guerra", Nif = "234567937", Email = "lucia.guerra147@upg.pt", Telefone = "912345717", Ativo = true, DataAdmissao = new DateTime(2019, 3, 11), Morada = "Alameda dos Estudantes, 59", DepartamentoId = (int?) deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 148, Nome = "Alexandre Campos", Nif = "234567938", Email = "alexandre.campos148@upg.pt", Telefone = "912345718", Ativo = true, DataAdmissao = new DateTime(2020, 9, 28), Morada = "Rua das Flores, 44", DepartamentoId = (int?) deptGestao?.DepartamentoId },
                new Docente { NumDocente = 149, Nome = "Carla Macedo", Nif = "234567939", Email = "carla.macedo149@upg.pt", Telefone = "912345719", Ativo = true, DataAdmissao = new DateTime(2021, 10, 18), Morada = "Avenida 25 de Abril, 78", DepartamentoId = (int?) deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 150, Nome = "Fernando Valente", Nif = "234567940", Email = "fernando.valente150@upg.pt", Telefone = "912345720", Ativo = true, DataAdmissao = new DateTime(2022, 9, 26), Morada = "Rua do Carmo, 101", DepartamentoId = (int?) deptMatematica?.DepartamentoId }
            };
            PopulateEstadoPossivel(db);
            PopulateCourseStates(db);
            PopulateStudents(db);
            PopulateServicosFuncionarios(db);
            PopulateServiceRequestTypes(db);
            PopulateServiceRequestCatalogItems(db);
            PopulateServiceRequestStatuses(db);
            PopulateServiceRequestPriorities(db);
            PopulateFuncionarios(db);
            PopulateServiceRequests(db);
        }

        private static void PopulateServiceRequestAttachments(UniversityDbContext db)
        {
            // If there are already attachments, do nothing (so the data is not duplicated on every start)
            if (db.ServiceRequestAttachments.Any()) return;

            // An attachment belongs to a request: if there are none yet, create two sample ones
            if (!db.ServiceRequests.Any())
            {
                var type = db.ServiceRequestTypes.OrderBy(t => t.ServiceRequestTypeId).FirstOrDefault();
                if (type == null)
                {
                    type = new ServiceRequestType { Name = "Certificate" };
                    db.ServiceRequestTypes.Add(type);
                }

                var status = db.ServiceRequestStatuses.OrderBy(s => s.DisplayOrder).FirstOrDefault();
                if (status == null)
                {
                    status = new ServiceRequestStatus { Name = "Pending", DisplayOrder = 1, Color = "warning" };
                    db.ServiceRequestStatuses.Add(status);
                }

                db.ServiceRequests.AddRange(
                    new ServiceRequest { Title = "Enrolment certificate for 2026", Type = type, Status = status, RequesterName = "Ana Silva", RequesterEmail = "ana.silva@example.com" },
                    new ServiceRequest { Title = "Grades transcript", Type = type, Status = status, RequesterName = "Rui Costa", RequesterEmail = "rui.costa@example.com" }
                );
                db.SaveChanges();
            }

            var requests = db.ServiceRequests.OrderBy(r => r.ServiceRequestId).Take(2).ToList();
            var first = requests[0].ServiceRequestId;
            var second = requests[requests.Count - 1].ServiceRequestId;

            var attachments = new List<ServiceRequestAttachment> {
                new ServiceRequestAttachment { ServiceRequestId = first, FileName = "enrolment-form.pdf", SizeInKb = 240, Description = "Signed enrolment form." },
                new ServiceRequestAttachment { ServiceRequestId = first, FileName = "student-card.jpg", SizeInKb = 850, Description = "Front of the student card." },
                new ServiceRequestAttachment { ServiceRequestId = second, FileName = "payment-receipt.pdf", SizeInKb = 120, Description = "Receipt of the transcript fee." },
                new ServiceRequestAttachment { ServiceRequestId = second, FileName = "id-document.png", SizeInKb = 1500 },
                new ServiceRequestAttachment { ServiceRequestId = second, FileName = "justification.docx", SizeInKb = 64, Description = "Why the document is needed." }
            };

            db.ServiceRequestAttachments.AddRange(attachments);
        }

        private static void PopulateEstadoPossivel(UniversityDbContext db)
        {
            if (db.EstadoPossivel.Any()) return;

            db.EstadoPossivel.AddRange(new List<EstadoPossivel> {
                new EstadoPossivel {
                    NomeEstado = "Submetida",
                    Descricao = "A candidatura foi submetida pelo estudante e aguarda análise."
                },
                new EstadoPossivel {
                    NomeEstado = "Em análise",
                    Descricao = "A candidatura está a ser analisada por um técnico dos serviços de ação social."
                },
                new EstadoPossivel {
                    NomeEstado = "A aguardar documentos",
                    Descricao = "Foram pedidos documentos em falta ou correções ao estudante."
                },
                new EstadoPossivel {
                    NomeEstado = "Aprovada",
                    Descricao = "A candidatura cumpre os critérios de elegibilidade e a bolsa foi atribuída."
                },
                new EstadoPossivel {
                    NomeEstado = "Rejeitada",
                    Descricao = "A candidatura não cumpre os critérios de elegibilidade."
                },
                new EstadoPossivel {
                    NomeEstado = "Cancelada",
                    Descricao = "A candidatura foi cancelada pelo estudante ou anulada pelos serviços."
                }
            });

            db.SaveChanges();
        }

        private static void PopulateServicosFuncionarios(UniversityDbContext db)
        {
            if (db.ServicoFuncionario.Any()) return;

            var servicos = new List<ServicoFuncionario>
            {
                new ServicoFuncionario { Nome = "Recursos Humanos", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Serviços Académicos", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Tecnologias de Informação", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Contabilidade e Finanças", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Manutenção e Instalações", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Biblioteca e Documentação", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Ação Social e Apoio ao Estudante", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Relações Internacionais e Mobilidade", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Comunicação e Imagem", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Gabinete Jurídico", Ativo = true, DataCriacao = DateTime.Now }
            };

            db.ServicoFuncionario.AddRange(servicos);

            db.SaveChanges();
        }

        internal static void PopulateServiceRequestTypes(UniversityDbContext? db)
        {
            if (db == null || db.ServiceRequestTypes.Any()) return;

            db.ServiceRequestTypes.AddRange(
                new ServiceRequestType { Name = "Certificate", Description = "Request an enrolment or attendance certificate." },
                new ServiceRequestType { Name = "Official document", Description = "Request an official academic document." },
                new ServiceRequestType { Name = "Student support", Description = "Ask for help or guidance from student services." },
                new ServiceRequestType { Name = "Maintenance", Description = "Report a problem in a building, room or equipment." },
                new ServiceRequestType { Name = "Other" }
            );
        }

        private static void PopulateServiceRequestCatalogItems(UniversityDbContext db)
        {
            // If there are already services, do nothing (so the data is not duplicated on every start)
            if (db.ServiceRequestCatalogItems.Any()) return;

            // Request types: reuse the ones that exist (by name) and create only the missing ones
            var types = db.ServiceRequestTypes.ToDictionary(t => t.Name, t => t.ServiceRequestTypeId, StringComparer.OrdinalIgnoreCase);
            var typeNames = new[] { "Certificate", "Official document", "Student support", "Maintenance" };

            foreach (var name in typeNames)
            {
                if (!types.ContainsKey(name))
                {
                    db.ServiceRequestTypes.Add(new ServiceRequestType { Name = name });
                }
            }
            db.SaveChanges();

            // Read them again so every type has its id
            types = db.ServiceRequestTypes.ToDictionary(t => t.Name, t => t.ServiceRequestTypeId, StringComparer.OrdinalIgnoreCase);

            var services = new List<ServiceRequestCatalogItem> {
                new ServiceRequestCatalogItem { Name = "Enrolment certificate", Description = "Official proof that the student is enrolled this year.", ServiceRequestTypeId = types["Certificate"], ProcessingDays = 3, RequiredDocuments = "Student card", IsActive = true },
                new ServiceRequestCatalogItem { Name = "Attendance certificate", Description = "Proof of attendance to the classes of a course.", ServiceRequestTypeId = types["Certificate"], ProcessingDays = 3, RequiredDocuments = "Student card", IsActive = true },
                new ServiceRequestCatalogItem { Name = "Grades transcript", Description = "Official list of the grades obtained so far.", ServiceRequestTypeId = types["Official document"], ProcessingDays = 5, RequiredDocuments = "Student card and payment receipt", IsActive = true },
                new ServiceRequestCatalogItem { Name = "Diploma copy", Description = "A certified copy of the diploma.", ServiceRequestTypeId = types["Official document"], ProcessingDays = 15, RequiredDocuments = "Identification document and payment receipt", IsActive = true },
                new ServiceRequestCatalogItem { Name = "Academic counselling", Description = "A meeting with the student support service.", ServiceRequestTypeId = types["Student support"], ProcessingDays = 7, IsActive = true },
                new ServiceRequestCatalogItem { Name = "Classroom equipment repair", Description = "Report a broken projector, computer or chair.", ServiceRequestTypeId = types["Maintenance"], ProcessingDays = 2, RequiredDocuments = "Room number and a short description", IsActive = true },
                new ServiceRequestCatalogItem { Name = "Paper enrolment form", Description = "Replaced by the online enrolment.", ServiceRequestTypeId = types["Official document"], ProcessingDays = 20, IsActive = false }
            };

            db.ServiceRequestCatalogItems.AddRange(services);
        }

        private static void PopulateServiceRequestStatuses(UniversityDbContext db)
        {
            if (db.ServiceRequestStatuses.Any()) return;

            var statuses = new List<ServiceRequestStatus> {
                new ServiceRequestStatus { Name = "Submitted", DisplayOrder = 1, Color = "secondary",
                    Description = "The request was received and is waiting to be reviewed." },
                new ServiceRequestStatus { Name = "In progress", DisplayOrder = 2, Color = "primary",
                    Description = "The administrative services are working on the request." },
                new ServiceRequestStatus { Name = "Waiting for information", DisplayOrder = 3, Color = "warning", RequiresNote = true,
                    Description = "More information or documents are needed from the requester." },
                new ServiceRequestStatus { Name = "Resolved", DisplayOrder = 4, Color = "success", IsFinal = true,
                    Description = "The request was completed." },
                new ServiceRequestStatus { Name = "Rejected", DisplayOrder = 5, Color = "danger", IsFinal = true, RequiresNote = true,
                    Description = "The request cannot be accepted; the note explains why." },
                new ServiceRequestStatus { Name = "Cancelled", DisplayOrder = 6, Color = "dark", IsFinal = true,
                    Description = "The request was cancelled." }
            };

            db.ServiceRequestStatuses.AddRange(statuses);
        }

        private static void PopulateServiceRequestPriorities(UniversityDbContext db)
        {
            // If there are already priorities, do nothing (so the data is not duplicated on every start)
            if (db.ServiceRequestPriorities.Any()) return;

            var priorities = new List<ServiceRequestPriority> {
                new ServiceRequestPriority { Name = "Low", Level = 1, ResponseDays = 14, Color = "success" },
                new ServiceRequestPriority { Name = "Medium", Level = 2, ResponseDays = 7, Color = "info" },
                new ServiceRequestPriority { Name = "High", Level = 3, ResponseDays = 3, Color = "warning" },
                new ServiceRequestPriority { Name = "Urgent", Level = 4, ResponseDays = 1, Color = "danger" }
            };

            db.ServiceRequestPriorities.AddRange(priorities);
        }

        private static void PopulateFuncionarios(UniversityDbContext db)
        {
            // 1. Garantir que existem Serviços na BD
            if (!db.ServicoFuncionario.Any())
            {
                var servicos = new List<ServicoFuncionario> {
                    new ServicoFuncionario { Nome = "Recursos Humanos", Ativo = true },
                    new ServicoFuncionario { Nome = "Serviços Académicos", Ativo = true },
                    new ServicoFuncionario { Nome = "Tecnologias de Informação", Ativo = true },
                    new ServicoFuncionario { Nome = "Gestão Financeira", Ativo = true }
                };

                db.ServicoFuncionario.AddRange(servicos);
                db.SaveChanges();
            }

            // 2. Se a tabela Funcionario já tiver registos, não faz nada
            if (db.Funcionario.Any()) return;

            // Obter os serviços da BD (ou o primeiro disponível como fallback seguro)
            var servicoPadrao = db.ServicoFuncionario.First();

            var servicoRH = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Recursos Humanos") ?? servicoPadrao;
            var servicoAcad = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Serviços Académicos") ?? servicoPadrao;
            var servicoTI = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Tecnologias de Informação") ?? servicoPadrao;
            var servicoFin = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Gestão Financeira") ?? servicoPadrao;

            // 3. Adicionar lista de Funcionários iniciais
            var funcionarios = new List<Funcionario> {
                new Funcionario {
                    Nome = "Ana Maria Silva",
                    Nif = "234567890",
                    Email = "ana.silva@upg.pt",
                    Telefone = "912345678",
                    Ativo = true,
                    DataAdmissao = new DateTime(2020, 3, 15),
                    Morada = "Av. são bento, 12, Guarda",
                    ServicoFuncionarioId = servicoRH.ServicoFuncionarioId
                },
                new Funcionario {
                    Nome = "Carlos Alberto Santos",
                    Nif = "245678901",
                    Email = "carlos.santos@upg.pt",
                    Telefone = "934567890",
                    Ativo = true,
                    DataAdmissao = new DateTime(2018, 9, 1),
                    Morada = "Rua Direita, 45, Guarda",
                    ServicoFuncionarioId = servicoTI.ServicoFuncionarioId
                },
                new Funcionario {
                    Nome = "Beatriz Rocha",
                    Nif = "256789012",
                    Email = "beatriz.rocha@upg.pt",
                    Telefone = "965432109",
                    Ativo = true,
                    DataAdmissao = new DateTime(2021, 1, 10),
                    Morada = "Rua Duque de bragança, 8, Guarda",
                    ServicoFuncionarioId = servicoAcad.ServicoFuncionarioId
                },
                new Funcionario {
                    Nome = "João Pedro Ferreira",
                    Nif = "267890123",
                    Email = "joao.ferreira@upg.pt",
                    Telefone = "921122334",
                    Ativo = false,
                    DataAdmissao = new DateTime(2019, 6, 20),
                    Morada = "Paiva couceiro, 102, Guarda",
                    ServicoFuncionarioId = servicoFin.ServicoFuncionarioId
                }
            };

            db.Funcionario.AddRange(funcionarios);
            db.SaveChanges();
        }

        // A request needs a type and a status, so it is only added when they already exist
        internal static void PopulateServiceRequests(UniversityDbContext? db)
        {
            if (db == null || db.ServiceRequests.Any()) return;

            db.Docentes.AddRange(docentes);
            db.SaveChanges();
        }

        private static void PopulateEstadoReservas(UniversityDbContext db)
        {
            if (db.EstadoReservas.Any()) return;

            var estados = new List<EstadoReserva>
            {
                
                new EstadoReserva { Nome = "Confirmada" },
                new EstadoReserva { Nome = "Cancelada" },
                new EstadoReserva { Nome = "Consumida" },
            };

            db.EstadoReservas.AddRange(estados);
            db.SaveChanges();
        }
    }
}