using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Models;

namespace UnivManagement.Data
{
    public static class SeedData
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
                new Departamento { Nome = "Informática", Ativo = true, DataCriacao = new DateTime(2020, 9, 1) },
                new Departamento { Nome = "Matemática", Ativo = true, DataCriacao = new DateTime(2020, 9, 1) },
                new Departamento { Nome = "Gestão", Ativo = true, DataCriacao = new DateTime(2020, 9, 1) }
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
                new Docente { NumDocente = 101, Nome = "Ana Sofia", Nif = "234567891", Email = "ana.sofia101@upg.pt", Telefone = "912345671", Ativo = true, DataAdmissao = new DateTime(2021, 9, 15), Morada = "Rua da Universidade, 10, 6300-559 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 102, Nome = "Carlos Ferreira", Nif = "234567892", Email = "carlos.ferreira102@upg.pt", Telefone = "912345672", Ativo = true, DataAdmissao = new DateTime(2022, 2, 1), Morada = "Avenida Central, 45, 6300-510 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 103, Nome = "Sofia Almeida", Nif = "234567893", Email = "sofia.almeida103@upg.pt", Telefone = "912345673", Ativo = true, DataAdmissao = new DateTime(2023, 10, 1), Morada = "Praça do Município, 8, 6300-854 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 104, Nome = "João Silva", Nif = "234567894", Email = "joao.silva104@upg.pt", Telefone = "912345674", Ativo = true, DataAdmissao = new DateTime(2019, 3, 10), Morada = "Rua de Santa Luzia, 12, 6300-746 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 105, Nome = "Mariana Costa", Nif = "234567895", Email = "mariana.costa105@upg.pt", Telefone = "912345675", Ativo = true, DataAdmissao = new DateTime(2020, 9, 14), Morada = "Avenida da Liberdade, 28, 6300-520 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 106, Nome = "Pedro Pereira", Nif = "234567896", Email = "pedro.pereira106@upg.pt", Telefone = "912345676", Ativo = true, DataAdmissao = new DateTime(2021, 10, 4), Morada = "Rua do Comércio, 77, 6300-677 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 107, Nome = "Inês Oliveira", Nif = "234567897", Email = "ines.oliveira107@upg.pt", Telefone = "912345677", Ativo = true, DataAdmissao = new DateTime(2018, 9, 17), Morada = "Alameda dos Estudantes, 5, 6300-560 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 108, Nome = "Tiago Rodrigues", Nif = "234567898", Email = "tiago.rodrigues108@upg.pt", Telefone = "912345678", Ativo = true, DataAdmissao = new DateTime(2022, 9, 12), Morada = "Rua das Flores, 33, 6300-704 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 109, Nome = "Beatriz Sousa", Nif = "234567899", Email = "beatriz.sousa109@upg.pt", Telefone = "912345679", Ativo = true, DataAdmissao = new DateTime(2023, 2, 6), Morada = "Avenida 25 de Abril, 91, 6300-505 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 110, Nome = "Diogo Carvalho", Nif = "234567900", Email = "diogo.carvalho110@upg.pt", Telefone = "912345680", Ativo = false, DataAdmissao = new DateTime(2017, 10, 2), Morada = "Rua do Carmo, 19, 6300-670 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 111, Nome = "Catarina Gomes", Nif = "234567901", Email = "catarina.gomes111@upg.pt", Telefone = "912345681", Ativo = true, DataAdmissao = new DateTime(2020, 2, 17), Morada = "Rua da Universidade, 24, 6300-559 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 112, Nome = "Miguel Lopes", Nif = "234567902", Email = "miguel.lopes112@upg.pt", Telefone = "912345682", Ativo = true, DataAdmissao = new DateTime(2021, 3, 1), Morada = "Avenida Central, 60, 6300-510 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 113, Nome = "Francisca Marques", Nif = "234567903", Email = "francisca.marques113@upg.pt", Telefone = "912345683", Ativo = true, DataAdmissao = new DateTime(2022, 10, 3), Morada = "Praça do Município, 14, 6300-854 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 114, Nome = "Rafael Mendes", Nif = "234567904", Email = "rafael.mendes114@upg.pt", Telefone = "912345684", Ativo = true, DataAdmissao = new DateTime(2023, 9, 11), Morada = "Rua de Santa Luzia, 52, 6300-746 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 115, Nome = "Leonor Nunes", Nif = "234567905", Email = "leonor.nunes115@upg.pt", Telefone = "912345685", Ativo = true, DataAdmissao = new DateTime(2019, 9, 16), Morada = "Avenida da Liberdade, 104, 6300-520 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 116, Nome = "André Ribeiro", Nif = "234567906", Email = "andre.ribeiro116@upg.pt", Telefone = "912345686", Ativo = true, DataAdmissao = new DateTime(2020, 10, 5), Morada = "Rua do Comércio, 18, 6300-677 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 117, Nome = "Rita Teixeira", Nif = "234567907", Email = "rita.teixeira117@upg.pt", Telefone = "912345687", Ativo = true, DataAdmissao = new DateTime(2021, 2, 15), Morada = "Alameda dos Estudantes, 41, 6300-560 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 118, Nome = "Gonçalo Azevedo", Nif = "234567908", Email = "goncalo.azevedo118@upg.pt", Telefone = "912345688", Ativo = true, DataAdmissao = new DateTime(2022, 3, 7), Morada = "Rua das Flores, 67, 6300-704 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 119, Nome = "Matilde Pinto", Nif = "234567909", Email = "matilde.pinto119@upg.pt", Telefone = "912345689", Ativo = true, DataAdmissao = new DateTime(2024, 2, 5), Morada = "Avenida 25 de Abril, 12, 6300-505 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 120, Nome = "Bruno Correia", Nif = "234567910", Email = "bruno.correia120@upg.pt", Telefone = "912345690", Ativo = false, DataAdmissao = new DateTime(2018, 2, 12), Morada = "Rua do Carmo, 83, 6300-670 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 121, Nome = "Helena Castro", Nif = "234567911", Email = "helena.castro121@upg.pt", Telefone = "912345691", Ativo = true, DataAdmissao = new DateTime(2019, 10, 7), Morada = "Rua da Universidade, 102, 6300-559 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 122, Nome = "Duarte Monteiro", Nif = "234567912", Email = "duarte.monteiro122@upg.pt", Telefone = "912345692", Ativo = true, DataAdmissao = new DateTime(2020, 9, 21), Morada = "Avenida Central, 15, 6300-510 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 123, Nome = "Joana Cardoso", Nif = "234567913", Email = "joana.cardoso123@upg.pt", Telefone = "912345693", Ativo = true, DataAdmissao = new DateTime(2021, 9, 20), Morada = "Praça do Município, 29, 6300-854 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 124, Nome = "Luís Rocha", Nif = "234567914", Email = "luis.rocha124@upg.pt", Telefone = "912345694", Ativo = true, DataAdmissao = new DateTime(2022, 2, 14), Morada = "Rua de Santa Luzia, 88, 6300-746 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 125, Nome = "Margarida Neves", Nif = "234567915", Email = "margarida.neves125@upg.pt", Telefone = "912345695", Ativo = true, DataAdmissao = new DateTime(2023, 10, 9), Morada = "Avenida da Liberdade, 54, 6300-520 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 126, Nome = "Eduardo Fonseca", Nif = "234567916", Email = "eduardo.fonseca126@upg.pt", Telefone = "912345696", Ativo = true, DataAdmissao = new DateTime(2018, 10, 1), Morada = "Rua do Comércio, 110, 6300-677 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 127, Nome = "Clara Tavares", Nif = "234567917", Email = "clara.tavares127@upg.pt", Telefone = "912345697", Ativo = true, DataAdmissao = new DateTime(2019, 2, 18), Morada = "Alameda dos Estudantes, 73, 6300-560 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 128, Nome = "Vasco Coelho", Nif = "234567918", Email = "vasco.coelho128@upg.pt", Telefone = "912345698", Ativo = true, DataAdmissao = new DateTime(2020, 3, 2), Morada = "Rua das Flores, 9, 6300-704 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 129, Nome = "Isabel Moreira", Nif = "234567919", Email = "isabel.moreira129@upg.pt", Telefone = "912345699", Ativo = true, DataAdmissao = new DateTime(2021, 10, 11), Morada = "Avenida 25 de Abril, 47, 6300-505 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 130, Nome = "Nuno Antunes", Nif = "234567920", Email = "nuno.antunes130@upg.pt", Telefone = "912345700", Ativo = false, DataAdmissao = new DateTime(2017, 9, 18), Morada = "Rua do Carmo, 36, 6300-670 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 131, Nome = "Sara Baptista", Nif = "234567921", Email = "sara.baptista131@upg.pt", Telefone = "912345701", Ativo = true, DataAdmissao = new DateTime(2022, 9, 19), Morada = "Rua da Universidade, 58, 6300-559 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 132, Nome = "Filipe Lourenço", Nif = "234567922", Email = "filipe.lourenco132@upg.pt", Telefone = "912345702", Ativo = true, DataAdmissao = new DateTime(2023, 2, 13), Morada = "Avenida Central, 92, 6300-510 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 133, Nome = "Teresa Vieira", Nif = "234567923", Email = "teresa.vieira133@upg.pt", Telefone = "912345703", Ativo = true, DataAdmissao = new DateTime(2024, 9, 16), Morada = "Praça do Município, 3, 6300-854 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 134, Nome = "Hugo Simões", Nif = "234567924", Email = "hugo.simoes134@upg.pt", Telefone = "912345704", Ativo = true, DataAdmissao = new DateTime(2018, 3, 5), Morada = "Rua de Santa Luzia, 21, 6300-746 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 135, Nome = "Patrícia Duarte", Nif = "234567925", Email = "patricia.duarte135@upg.pt", Telefone = "912345705", Ativo = true, DataAdmissao = new DateTime(2019, 10, 14), Morada = "Avenida da Liberdade, 76, 6300-520 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 136, Nome = "Rui Machado", Nif = "234567926", Email = "rui.machado136@upg.pt", Telefone = "912345706", Ativo = true, DataAdmissao = new DateTime(2020, 2, 10), Morada = "Rua do Comércio, 49, 6300-677 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 137, Nome = "Vera Esteves", Nif = "234567927", Email = "vera.esteves137@upg.pt", Telefone = "912345707", Ativo = true, DataAdmissao = new DateTime(2021, 9, 27), Morada = "Alameda dos Estudantes, 16, 6300-560 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 138, Nome = "Paulo Matos", Nif = "234567928", Email = "paulo.matos138@upg.pt", Telefone = "912345708", Ativo = true, DataAdmissao = new DateTime(2022, 10, 10), Morada = "Rua das Flores, 105, 6300-704 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 139, Nome = "Cristina Cunha", Nif = "234567929", Email = "cristina.cunha139@upg.pt", Telefone = "912345709", Ativo = true, DataAdmissao = new DateTime(2023, 9, 18), Morada = "Avenida 25 de Abril, 64, 6300-505 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 140, Nome = "Ricardo Faria", Nif = "234567930", Email = "ricardo.faria140@upg.pt", Telefone = "912345710", Ativo = false, DataAdmissao = new DateTime(2017, 2, 20), Morada = "Rua do Carmo, 51, 6300-670 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 141, Nome = "Sandra Brito", Nif = "234567931", Email = "sandra.brito141@upg.pt", Telefone = "912345711", Ativo = true, DataAdmissao = new DateTime(2020, 10, 12), Morada = "Rua da Universidade, 89, 6300-559 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 142, Nome = "Jorge Nogueira", Nif = "234567932", Email = "jorge.nogueira142@upg.pt", Telefone = "912345712", Ativo = true, DataAdmissao = new DateTime(2021, 2, 8), Morada = "Avenida Central, 112, 6300-510 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 143, Nome = "Cláudia Reis", Nif = "234567933", Email = "claudia.reis143@upg.pt", Telefone = "912345713", Ativo = true, DataAdmissao = new DateTime(2022, 3, 14), Morada = "Praça do Município, 22, 6300-854 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 144, Nome = "Vítor Peixoto", Nif = "234567934", Email = "vitor.peixoto144@upg.pt", Telefone = "912345714", Ativo = true, DataAdmissao = new DateTime(2023, 2, 20), Morada = "Rua de Santa Luzia, 67, 6300-746 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 145, Nome = "Marta Tavares", Nif = "234567935", Email = "marta.tavares145@upg.pt", Telefone = "912345715", Ativo = true, DataAdmissao = new DateTime(2024, 10, 7), Morada = "Avenida da Liberdade, 19, 6300-520 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 146, Nome = "Samuel Dias", Nif = "234567936", Email = "samuel.dias146@upg.pt", Telefone = "912345716", Ativo = true, DataAdmissao = new DateTime(2018, 9, 24), Morada = "Rua do Comércio, 94, 6300-677 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 147, Nome = "Lúcia Guerra", Nif = "234567937", Email = "lucia.guerra147@upg.pt", Telefone = "912345717", Ativo = true, DataAdmissao = new DateTime(2019, 3, 11), Morada = "Alameda dos Estudantes, 59, 6300-560 Guarda", DepartamentoId = deptMatematica?.DepartamentoId },
                new Docente { NumDocente = 148, Nome = "Alexandre Campos", Nif = "234567938", Email = "alexandre.campos148@upg.pt", Telefone = "912345718", Ativo = true, DataAdmissao = new DateTime(2020, 9, 28), Morada = "Rua das Flores, 44, 6300-704 Guarda", DepartamentoId = deptGestao?.DepartamentoId },
                new Docente { NumDocente = 149, Nome = "Carla Macedo", Nif = "234567939", Email = "carla.macedo149@upg.pt", Telefone = "912345719", Ativo = true, DataAdmissao = new DateTime(2021, 10, 18), Morada = "Avenida 25 de Abril, 78, 6300-505 Guarda", DepartamentoId = deptInformatica?.DepartamentoId },
                new Docente { NumDocente = 150, Nome = "Fernando Valente", Nif = "234567940", Email = "fernando.valente150@upg.pt", Telefone = "912345720", Ativo = true, DataAdmissao = new DateTime(2022, 9, 26), Morada = "Rua do Carmo, 101, 6300-670 Guarda", DepartamentoId = deptMatematica?.DepartamentoId }
            };
            db.Docentes.AddRange(docentes);
            db.SaveChanges();
            PopulateServiceRequestAttachments(db);
            PopulateFuncoesDocentes(db);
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
            PopulateDocentes(db);
            PopulateEstadoReservas(db);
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
                new ServicoFuncionario { Nome = "Gabinete Jurídico", Ativo = true, DataCriacao = DateTime.Now },
                new ServicoFuncionario { Nome = "Cantina Escolar", Ativo = true, DataCriacao = DateTime.Now
                }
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
            db.SaveChanges();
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
                    new ServicoFuncionario { Nome = "Contabilidade e Finanças", Ativo = true },
                    new ServicoFuncionario { Nome = "Manutenção e Instalações", Ativo = true },
                    new ServicoFuncionario { Nome = "Biblioteca e Documentação", Ativo = true },
                    new ServicoFuncionario { Nome = "Ação Social e Apoio ao Estudante", Ativo = true },
                    new ServicoFuncionario { Nome = "Relações Internacionais e Mobilidade", Ativo = true },
                    new ServicoFuncionario { Nome = "Comunicação e Imagem", Ativo = true },
                    new ServicoFuncionario { Nome = "Gabinete Jurídico", Ativo = true },
                    new ServicoFuncionario { Nome = "Cantina Escolar", Ativo = true }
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
            var servicoFin = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Contabilidade e Finanças") ?? servicoPadrao;
            var servicoManut = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Manutenção e Instalações") ?? servicoPadrao;
            var servicoBiblio = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Biblioteca e Documentação") ?? servicoPadrao;
            var servicoAcaoSocial = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Ação Social e Apoio ao Estudante") ?? servicoPadrao;
            var servicoRI = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Relações Internacionais e Mobilidade") ?? servicoPadrao;
            var servicoCom = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Comunicação e Imagem") ?? servicoPadrao;
            var servicoJur = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Gabinete Jurídico") ?? servicoPadrao;
            var servicoCantina = db.ServicoFuncionario.FirstOrDefault(s => s.Nome == "Cantina Escolar") ?? servicoPadrao;


            Funcionario F(string nome, string nif, string email, string telefone, bool ativo,
                          DateTime admissao, string morada, ServicoFuncionario servico) => new Funcionario
                          {
                              Nome = nome,
                              Nif = nif,
                              Email = email,
                              Telefone = telefone,
                              Ativo = ativo,
                              DataAdmissao = admissao,
                              Morada = morada,
                              ServicoFuncionarioId = servico.ServicoFuncionarioId
                          };

            // 3. Adicionar lista de Funcionários iniciais
            var funcionarios = new List<Funcionario>
            {
                F("Ana Maria Silva", "230137911", "ana.silva@upg.pt", "933530829", true, new DateTime(2017, 11, 2), "Av. São Miguel, 138, Guarda", servicoRH),
                F("Carlos Alberto Santos", "230275834", "carlos.santos@upg.pt", "917135241", true, new DateTime(2023, 1, 17), "Rua Comandante Salgueiro Maia, 10, Guarda", servicoTI),
                F("Beatriz João Rocha", "230413757", "beatriz.rocha@upg.pt", "918275367", true, new DateTime(2018, 2, 8), "Av. São Miguel, 142, Guarda", servicoAcad),
                F("João Pedro Ferreira", "230551670", "joao.ferreira@upg.pt", "961991709", false, new DateTime(2023, 2, 8), "Av. Rainha D. Amélia, 150, Guarda", servicoFin),
                F("Helena Matos Pedro", "230689590", "helena.pedro@upg.pt", "917655194", true, new DateTime(2006, 4, 2), "Rua Paiva Couceiro, 35, Guarda", servicoRI),
                F("Rui Carvalho Pedro", "230827519", "rui.pedro@upg.pt", "938031986", true, new DateTime(2009, 9, 4), "Rua Tenente Valadim, 79, Guarda", servicoTI),
                F("Flavia Teresa Gomes", "230965431", "flavia.gomes@upg.pt", "922728987", true, new DateTime(2023, 10, 21), "Rua Comandante Salgueiro Maia, 96, Guarda", servicoAcaoSocial),
                F("Paulo Dos Santos Nunes", "231103352", "paulo.nunes@upg.pt", "912053424", true, new DateTime(2023, 1, 20), "Rua Comandante Salgueiro Maia, 128, Guarda", servicoRI),
                F("Sónia Maria Lopes", "231241275", "sonia.lopes@upg.pt", "966270514", true, new DateTime(2019, 10, 15), "Rua do Encontro, 77, Guarda", servicoJur),
                F("Ricardo Jorge Pires", "231379196", "ricardo.pires@upg.pt", "924015985", true, new DateTime(2012, 2, 19), "Av. Monsenhor Mendes do Carmo, 135, Guarda", servicoCantina),
                F("Miguel Almeida Teixeira", "231517106", "miguel.teixeira@upg.pt", "966762565", true, new DateTime(2019, 5, 20), "Av. São Miguel, 31, Guarda", servicoBiblio),
                F("Inês João Figueiredo", "231655029", "ines.figueiredo@upg.pt", "963767604", true, new DateTime(2015, 3, 16), "Rua Francisco de Passos, 11, Guarda", servicoRH),
                F("Tiago Silva Cardoso", "231792948", "tiago.cardoso@upg.pt", "916263809", true, new DateTime(2015, 12, 12), "Rua Tenente Valadim, 128, Guarda", servicoCom),
                F("Daniel Bento Abreu", "231930860", "daniel.abreu@upg.pt", "962153650", true, new DateTime(2007, 5, 16), "Rua dos Álamos, 17, Guarda", servicoCantina),
                F("Fernanda Ana Costa", "232068780", "fernanda.costa@upg.pt", "916194349", true, new DateTime(2025, 10, 22), "Rua General Humberto Delgado, 115, Guarda", servicoAcaoSocial),
                F("António João Marques", "232206708", "antonio.marques@upg.pt", "937472506", true, new DateTime(2016, 1, 15), "Rua do Encontro, 44, Guarda", servicoRI),
                F("Cláudia Rebelo Cunha", "232344620", "claudia.cunha@upg.pt", "919282794", true, new DateTime(2006, 4, 25), "Av. Monsenhor Mendes do Carmo, 34, Guarda", servicoBiblio),
                F("José Manuel Batista", "232482543", "jose.batista@upg.pt", "927675615", false, new DateTime(2017, 8, 3), "Rua Duque de Bragança, 115, Guarda", servicoManut),
                F("Rosa Almeida Pinheiro", "232620466", "rosa.pinheiro@upg.pt", "965661367", true, new DateTime(2009, 7, 28), "Rua Paiva Couceiro, 72, Guarda", servicoJur),
                F("Luís Tomás Fonseca", "232758387", "luis.fonseca@upg.pt", "967019181", true, new DateTime(2017, 4, 5), "Av. São Miguel, 46, Guarda", servicoManut),
                F("Joaquim Duarte Valente", "232896291", "joaquim.valente@upg.pt", "924891590", true, new DateTime(2012, 1, 16), "Rua General Humberto Delgado, 47, Guarda", servicoJur),
                F("Margarida Isabel Dias", "233034218", "margarida.dias@upg.pt", "935730012", true, new DateTime(2005, 3, 14), "Rua Paiva Couceiro, 95, Guarda", servicoFin),
                F("Pedro Almeida Henriques", "233172130", "pedro.henriques@upg.pt", "933105398", true, new DateTime(2021, 10, 21), "Av. Rainha D. Amélia, 14, Guarda", servicoAcad),
                F("Isabel Simão Moura", "233310053", "isabel.moura@upg.pt", "967583025", true, new DateTime(2017, 7, 13), "Av. São Miguel, 124, Guarda", servicoRH),
                F("Vasco Pedro Esteves", "233447970", "vasco.esteves@upg.pt", "962044345", true, new DateTime(2011, 2, 7), "Largo Dr. Sá Carneiro, 42, Guarda", servicoAcaoSocial),
                F("Marta Da Silva Ribeiro", "233585893", "marta.ribeiro@upg.pt", "916705153", true, new DateTime(2024, 1, 4), "Rua Direita, 146, Guarda", servicoJur),
                F("Nuno Tiago Alves", "233723811", "nuno.alves@upg.pt", "922702289", true, new DateTime(2016, 10, 1), "Av. São Miguel, 54, Guarda", servicoRI),
                F("Catarina Simões Mendes", "233861734", "catarina.mendes@upg.pt", "963492263", false, new DateTime(2025, 5, 12), "Rua Tenente Valadim, 94, Guarda", servicoAcad),
                F("Filipe Manuel Antunes", "233999655", "filipe.antunes@upg.pt", "963060950", true, new DateTime(2008, 8, 15), "Largo Dr. Sá Carneiro, 124, Guarda", servicoTI),
                F("Sara Maria Oliveira", "234137576", "sara.oliveira@upg.pt", "932440905", true, new DateTime(2009, 2, 24), "Rua do Encontro, 68, Guarda", servicoAcaoSocial),
                F("Hugo Santo Martins", "234275480", "hugo.martins@upg.pt", "963708490", true, new DateTime(2021, 1, 7), "Rua Paiva Couceiro, 93, Guarda", servicoAcad),
                F("Joana Alexandre Barros", "234413409", "joana.barros@upg.pt", "921453697", true, new DateTime(2021, 5, 21), "Rua General Humberto Delgado, 24, Guarda", servicoManut),
                F("Bruno Tavares Tiago", "234551321", "bruno.tiago@upg.pt", "939697256", true, new DateTime(2016, 3, 12), "Rua da Estação, 58, Guarda", servicoCom),
                F("Patrícia Natália Freitas", "234689242", "patricia.freitas@upg.pt", "934742018", true, new DateTime(2024, 4, 26), "Rua Comandante Salgueiro Maia, 103, Guarda", servicoManut),
                F("André Bento Coelho", "234827165", "andre.coelho@upg.pt", "924354067", true, new DateTime(2021, 8, 12), "Rua dos Álamos, 8, Guarda", servicoCom),
                F("Raquel Sousa Dos Santos", "234965088", "raquel.santos@upg.pt", "915687865", true, new DateTime(2020, 5, 7), "Rua dos Álamos, 89, Guarda", servicoRI),
                F("Diogo Filipe Lourenço", "235103004", "diogo.lourenco@upg.pt", "966863966", false, new DateTime(2016, 2, 8), "Av. São Miguel, 59, Guarda", servicoCantina),
                F("Cristina Da Silva Monteiro", "235240923", "cristina.monteiro@upg.pt", "964300181", true, new DateTime(2015, 4, 16), "Rua Tenente Valadim, 1, Guarda", servicoBiblio),
                F("Manuel Jorge Correia", "235378844", "manuel.correia@upg.pt", "966771478", true, new DateTime(2025, 2, 27), "Av. Rainha D. Amélia, 31, Guarda", servicoCom),
                F("Lúcia Noel Santos", "235516767", "lucia.santos@upg.pt", "964344024", true, new DateTime(2020, 3, 14), "Rua da Estação, 86, Guarda", servicoBiblio),
                F("Gonçalo Fonseca Pacheco", "235654671", "goncalo.pacheco@upg.pt", "917641067", true, new DateTime(2019, 7, 24), "Av. São Miguel, 41, Guarda", servicoRH),
                F("Manuel Martins Antunes", "235792594", "manuel.antunes@upg.pt", "923131350", true, new DateTime(2005, 3, 19), "Largo Dr. Sá Carneiro, 38, Guarda", servicoFin),
                F("Maria do Carmo Vaz", "235930512", "maria.vaz@upg.pt", "966878862", true, new DateTime(2009, 9, 18), "Rua Duque de Bragança, 6, Guarda", servicoCantina),
                F("Armando Antonio Rodrigues", "236068431", "armando.rodrigues@upg.pt", "912724228", true, new DateTime(2021, 12, 5), "Rua Francisco de Passos, 50, Guarda", servicoFin),
                F("Fátima Neves Garcia", "236206354", "fatima.garcia@upg.pt", "921469656", true, new DateTime(2013, 4, 10), "Rua Paiva Couceiro, 62, Guarda", servicoTI)
            };
            db.Funcionario.AddRange(funcionarios);
            db.SaveChanges();
        }

        // A request needs a type and a status, so it is only added when they already exist
        internal static void PopulateServiceRequests(UniversityDbContext? db)
        {
            if (db == null || db.ServiceRequests.Any()) return;

            var types = db.ServiceRequestTypes.OrderBy(t => t.ServiceRequestTypeId).ToList();
            var statuses = db.ServiceRequestStatuses.OrderBy(s => s.DisplayOrder).ToList();
            var open = statuses.Where(s => !s.IsFinal).ToList();
            var closed = statuses.FirstOrDefault(s => s.IsFinal);
            if (types.Count == 0 || open.Count == 0) return;

            // The type with this name, or the first one if it does not exist
            int TypeId(string name) => (types.FirstOrDefault(t => t.Name == name) ?? types[0]).ServiceRequestTypeId;

            var submitted = open[0];
            var inProgress = open[Math.Min(1, open.Count - 1)];
            var now = DateTime.Now;

            db.ServiceRequests.AddRange(
                new ServiceRequest
                {
                    Title = "Enrolment certificate",
                    Description = "I need an enrolment certificate to apply for a scholarship.",
                    ServiceRequestTypeId = TypeId("Certificate"),
                    ServiceRequestStatusId = submitted.ServiceRequestStatusId,
                    RequesterName = "Ana Costa",
                    RequesterEmail = "ana.costa@example.com",
                    CreatedAt = now.AddDays(-5)
                },
                new ServiceRequest
                {
                    Title = "Copy of my transcript of records",
                    ServiceRequestTypeId = TypeId("Official document"),
                    ServiceRequestStatusId = inProgress.ServiceRequestStatusId,
                    RequesterName = "Rui Santos",
                    RequesterEmail = "rui.santos@example.com",
                    AssignedTo = "Academic office",
                    CreatedAt = now.AddDays(-4),
                    UpdatedAt = now.AddDays(-2)
                },
                new ServiceRequest
                {
                    Title = "Help choosing an elective course",
                    Description = "I would like some guidance before the enrolment period ends.",
                    ServiceRequestTypeId = TypeId("Student support"),
                    ServiceRequestStatusId = (closed ?? inProgress).ServiceRequestStatusId,
                    RequesterName = "Marta Lopes",
                    RequesterEmail = "marta.lopes@example.com",
                    AssignedTo = "Student services",
                    CreatedAt = now.AddDays(-10),
                    UpdatedAt = now.AddDays(-7),
                    ClosedAt = closed == null ? null : now.AddDays(-7)
                },
                new ServiceRequest
                {
                    Title = "Broken projector in room B2.07",
                    Description = "The projector does not turn on, so the lessons cannot use it.",
                    ServiceRequestTypeId = TypeId("Maintenance"),
                    ServiceRequestStatusId = inProgress.ServiceRequestStatusId,
                    RequesterName = "Pedro Alves",
                    RequesterEmail = "pedro.alves@example.com",
                    AssignedTo = "Maintenance team",
                    CreatedAt = now.AddDays(-2),
                    UpdatedAt = now.AddDays(-1)
                },
                new ServiceRequest
                {
                    Title = "Change of contact details",
                    ServiceRequestTypeId = TypeId("Other"),
                    ServiceRequestStatusId = submitted.ServiceRequestStatusId,
                    RequesterName = "Inês Ferreira",
                    RequesterEmail = "ines.ferreira@example.com",
                    CreatedAt = now.AddDays(-1)
                }
            );
        }

        private static void PopulateStudents(UniversityDbContext dbContext)
        {
            if (dbContext.Student.Any()) return;

            var students = new List<Student>
            {
                /* 1000001 */ new Student { NumStudent = "1000001", Name = "Ana Silva",           Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 3, 15),  Address = "Rua das Flores, 12, Lisboa",            NIF = "123456789", Email = "ana.silva@uni.pt",          CountryPhoneCode = "+351", Telephone = "912345678" },
                /* 1000002 */ new Student { NumStudent = "1000002", Name = "Bruno Costa",         Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 7, 22),  Address = "Avenida da Liberdade, 45, Porto",        NIF = "987654322", Email = "bruno.costa@uni.pt",        CountryPhoneCode = "+351", Telephone = "913456789" },
                /* 1000003 */ new Student { NumStudent = "1000003", Name = "Carla Mendes",        Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2012, 1, 10),  Address = "Praça do Comércio, 3, Coimbra",           NIF = "111222338", Email = "carla.mendes@uni.pt",       CountryPhoneCode = "+351", Telephone = "914567890" },
                /* 1000004 */ new Student { NumStudent = "1000004", Name = "David Johnson",       Gender = "M", Nationality = "Britânica",  BirthDate = new DateOnly(2001, 11, 5),  Address = "Rua de São Bento, 78, Braga",             NIF = "222333448", Email = "david.johnson@uni.pt",      CountryPhoneCode = "+44",  Telephone = "7911123456" },
                /* 1000005 */ new Student { NumStudent = "1000005", Name = "Eva Rodrigues",       Gender = "F", Nationality = "Brasileira", BirthDate = new DateOnly(1998, 9, 30),  Address = "Rua Augusta, 100, Lisboa",                NIF = "333444558", Email = "eva.rodrigues@uni.pt",      CountryPhoneCode = "+55",  Telephone = "11987654321" },
                /* 1000006 */ new Student { NumStudent = "1000006", Name = "Pedro Silva",         Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 5, 18),  Address = "Rua das Flores, 12, Lisboa",              NIF = "555666492", Email = "pedro.silva@uni.pt",        CountryPhoneCode = "+351", Telephone = "912345698" },

                /* 1000007 */ new Student { NumStudent = "1000007", Name = "João Pereira",        Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 4, 12),  Address = "Rua do Sol, 8, Aveiro",                   NIF = "200000004", Email = "joao.pereira@uni.pt",       CountryPhoneCode = "+351", Telephone = "916000001" },
                /* 1000008 */ new Student { NumStudent = "1000008", Name = "Maria Santos",        Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 6, 3),   Address = "Travessa do Carmo, 14, Setúbal",          NIF = "200000012", Email = "maria.santos@uni.pt",       CountryPhoneCode = "+351", Telephone = "916000002" },
                /* 1000009 */ new Student { NumStudent = "1000009", Name = "Miguel Ferreira",     Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 9, 21),  Address = "Rua Nova, 27, Viseu",                     NIF = "200000020", Email = "miguel.ferreira@uni.pt",    CountryPhoneCode = "+351", Telephone = "916000003" },
                /* 1000010 */ new Student { NumStudent = "1000010", Name = "Sofia Oliveira",      Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 1, 8),   Address = "Alameda D. Afonso, 3, Guimarães",         NIF = "200000039", Email = "sofia.oliveira@uni.pt",     CountryPhoneCode = "+351", Telephone = "916000004" },
                /* 1000011 */ new Student { NumStudent = "1000011", Name = "Tiago Almeida",       Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 11, 30), Address = "Rua das Pedras, 22, Faro",                NIF = "200000047", Email = "tiago.almeida@uni.pt",      CountryPhoneCode = "+351", Telephone = "916000005" },
                /* 1000012 */ new Student { NumStudent = "1000012", Name = "Beatriz Costa",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 3, 5),   Address = "Praça Velha, 9, Leiria",                  NIF = "200000055", Email = "beatriz.costa@uni.pt",      CountryPhoneCode = "+351", Telephone = "916000006" },
                /* 1000013 */ new Student { NumStudent = "1000013", Name = "Ricardo Rodrigues",   Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 7, 17),  Address = "Rua da Sé, 55, Évora",                    NIF = "200000063", Email = "ricardo.rodrigues@uni.pt",  CountryPhoneCode = "+351", Telephone = "916000007" },
                /* 1000014 */ new Student { NumStudent = "1000014", Name = "Inês Martins",        Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2003, 2, 14),  Address = "Rua do Comércio, 18, Santarém",           NIF = "200000071", Email = "ines.martins@uni.pt",       CountryPhoneCode = "+351", Telephone = "916000008" },
                /* 1000015 */ new Student { NumStudent = "1000015", Name = "André Sousa",         Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 8, 22),  Address = "Avenida Central, 41, Vila Real",          NIF = "200000080", Email = "andre.sousa@uni.pt",        CountryPhoneCode = "+351", Telephone = "916000009" },
                /* 1000016 */ new Student { NumStudent = "1000016", Name = "Mariana Fernandes",   Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 12, 9),  Address = "Rua do Carmo, 7, Bragança",               NIF = "200000098", Email = "mariana.fernandes@uni.pt",  CountryPhoneCode = "+351", Telephone = "916000010" },

                /* 1000017 */ new Student { NumStudent = "1000017", Name = "Filipe Gonçalves",    Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 5, 27),  Address = "Rua Nova do Almada, 30, Guarda",          NIF = "200000101", Email = "filipe.goncalves@uni.pt",   CountryPhoneCode = "+351", Telephone = "916000011" },
                /* 1000018 */ new Student { NumStudent = "1000018", Name = "Catarina Gomes",      Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 9, 11),  Address = "Largo do Município, 5, Castelo Branco",   NIF = "200000110", Email = "catarina.gomes@uni.pt",     CountryPhoneCode = "+351", Telephone = "916000012" },
                /* 1000019 */ new Student { NumStudent = "1000019", Name = "Rui Lopes",           Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 4, 3),   Address = "Rua Direita, 12, Beja",                   NIF = "200000128", Email = "rui.lopes@uni.pt",          CountryPhoneCode = "+351", Telephone = "916000013" },
                /* 1000020 */ new Student { NumStudent = "1000020", Name = "Joana Marques",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 6, 18),  Address = "Rua da República, 66, Portalegre",        NIF = "200000136", Email = "joana.marques@uni.pt",      CountryPhoneCode = "+351", Telephone = "916000014" },
                /* 1000021 */ new Student { NumStudent = "1000021", Name = "Nuno Alves",          Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 10, 25), Address = "Avenida dos Combatentes, 19, Funchal",    NIF = "200000144", Email = "nuno.alves@uni.pt",         CountryPhoneCode = "+351", Telephone = "916000015" },
                /* 1000022 */ new Student { NumStudent = "1000022", Name = "Rita Ribeiro",        Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2003, 7, 4),   Address = "Rua do Mercado, 33, Ponta Delgada",       NIF = "200000152", Email = "rita.ribeiro@uni.pt",       CountryPhoneCode = "+351", Telephone = "916000016" },
                /* 1000023 */ new Student { NumStudent = "1000023", Name = "Diogo Pinto",         Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 11, 14), Address = "Rua da Liberdade, 87, Viana do Castelo",  NIF = "200000160", Email = "diogo.pinto@uni.pt",        CountryPhoneCode = "+351", Telephone = "916000017" },
                /* 1000024 */ new Student { NumStudent = "1000024", Name = "Teresa Carvalho",     Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 3, 21),  Address = "Largo da Sé, 2, Braga",                   NIF = "200000179", Email = "teresa.carvalho@uni.pt",    CountryPhoneCode = "+351", Telephone = "916000018" },
                /* 1000025 */ new Student { NumStudent = "1000025", Name = "Pedro Teixeira",      Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 5, 30),  Address = "Rua de Santa Catarina, 55, Porto",        NIF = "200000187", Email = "pedro.teixeira@uni.pt",     CountryPhoneCode = "+351", Telephone = "916000019" },
                /* 1000026 */ new Student { NumStudent = "1000026", Name = "Marta Moreira",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 8, 12),  Address = "Avenida da Boavista, 120, Porto",         NIF = "200000195", Email = "marta.moreira@uni.pt",      CountryPhoneCode = "+351", Telephone = "916000020" },

                /* 1000027 */ new Student { NumStudent = "1000027", Name = "Luís Correia",        Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 2, 27),  Address = "Rua Garrett, 88, Lisboa",                 NIF = "200000209", Email = "luis.correia@uni.pt",       CountryPhoneCode = "+351", Telephone = "917000001" },
                /* 1000028 */ new Student { NumStudent = "1000028", Name = "Ana Mendes",          Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 7, 9),   Address = "Avenida Almirante Reis, 42, Lisboa",      NIF = "200000217", Email = "ana.mendes@uni.pt",         CountryPhoneCode = "+351", Telephone = "917000002" },
                /* 1000029 */ new Student { NumStudent = "1000029", Name = "Carlos Nunes",        Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 1, 15),  Address = "Rua do Ouro, 31, Lisboa",                 NIF = "200000225", Email = "carlos.nunes@uni.pt",       CountryPhoneCode = "+351", Telephone = "917000003" },
                /* 1000030 */ new Student { NumStudent = "1000030", Name = "Patrícia Soares",     Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 4, 6),   Address = "Rua Augusta, 200, Lisboa",                NIF = "200000233", Email = "patricia.soares@uni.pt",    CountryPhoneCode = "+351", Telephone = "917000004" },
                /* 1000031 */ new Student { NumStudent = "1000031", Name = "António Vieira",      Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 6, 22),  Address = "Praça do Município, 14, Lisboa",          NIF = "200000241", Email = "antonio.vieira@uni.pt",     CountryPhoneCode = "+351", Telephone = "917000005" },
                /* 1000032 */ new Student { NumStudent = "1000032", Name = "Helena Monteiro",     Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 12, 3),  Address = "Travessa do Sol, 8, Cascais",             NIF = "200000250", Email = "helena.monteiro@uni.pt",    CountryPhoneCode = "+351", Telephone = "917000006" },
                /* 1000033 */ new Student { NumStudent = "1000033", Name = "Paulo Cardoso",       Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2003, 8, 17),  Address = "Avenida do Mar, 26, Sesimbra",            NIF = "200000268", Email = "paulo.cardoso@uni.pt",      CountryPhoneCode = "+351", Telephone = "917000007" },
                /* 1000034 */ new Student { NumStudent = "1000034", Name = "Cláudia Rocha",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 5, 29),  Address = "Rua das Amoreiras, 11, Sintra",           NIF = "200000276", Email = "claudia.rocha@uni.pt",      CountryPhoneCode = "+351", Telephone = "917000008" },
                /* 1000035 */ new Student { NumStudent = "1000035", Name = "Bruno Neves",         Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 10, 12), Address = "Estrada da Luz, 99, Oeiras",              NIF = "200000284", Email = "bruno.neves@uni.pt",        CountryPhoneCode = "+351", Telephone = "917000009" },
                /* 1000036 */ new Student { NumStudent = "1000036", Name = "Sandra Coelho",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 3, 8),   Address = "Rua dos Navegantes, 45, Almada",          NIF = "200000292", Email = "sandra.coelho@uni.pt",      CountryPhoneCode = "+351", Telephone = "917000010" },

                /* 1000037 */ new Student { NumStudent = "1000037", Name = "Hugo Cruz",           Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 9, 19),  Address = "Avenida da República, 22, Barreiro",      NIF = "200000306", Email = "hugo.cruz@uni.pt",          CountryPhoneCode = "+351", Telephone = "917000011" },
                /* 1000038 */ new Student { NumStudent = "1000038", Name = "Vera Cunha",          Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 6, 25),  Address = "Rua do Mercado, 7, Setúbal",              NIF = "200000314", Email = "vera.cunha@uni.pt",         CountryPhoneCode = "+351", Telephone = "917000012" },
                /* 1000039 */ new Student { NumStudent = "1000039", Name = "Sérgio Pires",        Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 11, 2),  Address = "Largo do Chafariz, 3, Leiria",            NIF = "200000322", Email = "sergio.pires@uni.pt",       CountryPhoneCode = "+351", Telephone = "917000013" },
                /* 1000040 */ new Student { NumStudent = "1000040", Name = "Cristina Ramos",      Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 1, 30),  Address = "Rua da Estação, 68, Coimbra",             NIF = "200000330", Email = "cristina.ramos@uni.pt",     CountryPhoneCode = "+351", Telephone = "917000014" },
                /* 1000041 */ new Student { NumStudent = "1000041", Name = "Marco Reis",          Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 7, 7),   Address = "Avenida Sá da Bandeira, 15, Aveiro",      NIF = "200000349", Email = "marco.reis@uni.pt",         CountryPhoneCode = "+351", Telephone = "917000015" },
                /* 1000042 */ new Student { NumStudent = "1000042", Name = "Susana Simões",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2003, 4, 24),  Address = "Rua do Pinhal, 40, Viseu",                NIF = "200000357", Email = "susana.simoes@uni.pt",      CountryPhoneCode = "+351", Telephone = "917000016" },
                /* 1000043 */ new Student { NumStudent = "1000043", Name = "Alexandre Antunes",   Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 12, 13), Address = "Praça da República, 11, Braga",           NIF = "200000365", Email = "alexandre.antunes@uni.pt",  CountryPhoneCode = "+351", Telephone = "917000017" },
                /* 1000044 */ new Student { NumStudent = "1000044", Name = "Daniela Matos",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 8, 5),   Address = "Rua dos Combatentes, 84, Guimarães",      NIF = "200000373", Email = "daniela.matos@uni.pt",      CountryPhoneCode = "+351", Telephone = "917000018" },
                /* 1000045 */ new Student { NumStudent = "1000045", Name = "Gonçalo Fonseca",     Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 5, 16),  Address = "Avenida Central, 5, Faro",                NIF = "200000381", Email = "goncalo.fonseca@uni.pt",    CountryPhoneCode = "+351", Telephone = "917000019" },
                /* 1000046 */ new Student { NumStudent = "1000046", Name = "Bárbara Machado",     Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 2, 21),  Address = "Rua do Carmo, 60, Évora",                 NIF = "200000390", Email = "barbara.machado@uni.pt",    CountryPhoneCode = "+351", Telephone = "917000020" },

                /* 1000047 */ new Student { NumStudent = "1000047", Name = "Rodrigo Araújo",      Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1999, 3, 29),  Address = "Largo da Matriz, 4, Bragança",            NIF = "200000403", Email = "rodrigo.araujo@uni.pt",     CountryPhoneCode = "+351", Telephone = "918000001" },
                /* 1000048 */ new Student { NumStudent = "1000048", Name = "Liliana Barbosa",     Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 10, 8),  Address = "Rua Nova, 56, Guarda",                    NIF = "200000411", Email = "liliana.barbosa@uni.pt",    CountryPhoneCode = "+351", Telephone = "918000002" },
                /* 1000049 */ new Student { NumStudent = "1000049", Name = "Fernando Tavares",    Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(1998, 6, 12),  Address = "Avenida do Brasil, 12, Castelo Branco",   NIF = "200000420", Email = "fernando.tavares@uni.pt",   CountryPhoneCode = "+351", Telephone = "918000003" },
                /* 1000050 */ new Student { NumStudent = "1000050", Name = "Sónia Campos",        Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2002, 1, 4),   Address = "Rua das Flores, 77, Santarém",            NIF = "200000438", Email = "sonia.campos@uni.pt",       CountryPhoneCode = "+351", Telephone = "918000004" },
                /* 1000051 */ new Student { NumStudent = "1000051", Name = "Jorge Baptista",      Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 9, 27),  Address = "Travessa do Rosário, 9, Beja",            NIF = "200000446", Email = "jorge.baptista@uni.pt",     CountryPhoneCode = "+351", Telephone = "918000005" },
                /* 1000052 */ new Student { NumStudent = "1000052", Name = "Andreia Freitas",     Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2003, 5, 11),  Address = "Rua do Sol, 30, Portalegre",              NIF = "200000454", Email = "andreia.freitas@uni.pt",    CountryPhoneCode = "+351", Telephone = "918000006" },
                /* 1000053 */ new Student { NumStudent = "1000053", Name = "Raquel Amaral",       Gender = "F", Nationality = "Portuguesa", BirthDate = new DateOnly(2001, 8, 15),  Address = "Avenida das Descobertas, 27, Funchal",    NIF = "200000462", Email = "raquel.amaral@uni.pt",      CountryPhoneCode = "+351", Telephone = "918000007" },
                /* 1000054 */ new Student { NumStudent = "1000054", Name = "Simão Barros",        Gender = "M", Nationality = "Portuguesa", BirthDate = new DateOnly(2000, 11, 23), Address = "Rua Nova, 3, Ponta Delgada",              NIF = "200000470", Email = "simao.barros@uni.pt",       CountryPhoneCode = "+351", Telephone = "918000008" },
                /* 1000055 */ new Student { NumStudent = "1000055", Name = "Elena García",        Gender = "F", Nationality = "Espanhola",  BirthDate = new DateOnly(2001, 4, 18),  Address = "Rua de São Bento, 100, Lisboa",           NIF = "200000489", Email = "elena.garcia@uni.pt",       CountryPhoneCode = "+34",  Telephone = "612345678" },
                /* 1000056 */ new Student { NumStudent = "1000056", Name = "Lukas Meyer",         Gender = "M", Nationality = "Alemã",      BirthDate = new DateOnly(1999, 12, 6),  Address = "Avenida da Liberdade, 50, Lisboa",        NIF = "200000497", Email = "lukas.meyer@uni.pt",        CountryPhoneCode = "+49",  Telephone = "15112345678" },
            };

            dbContext.Student.AddRange(students);
            dbContext.SaveChanges();
        }

        private static void PopulateCourseStates(UniversityDbContext dbContext)
        {
            if (dbContext.CourseState.Any()) return;

            var courseStates = new List<CourseState>
            {
                new CourseState { Name = "DRAFT", Description = "Curso em preparação, ainda não publicado."},
                new CourseState { Name = "ACTIVE", Description = "Curso a decorrer normalmente."},
                new CourseState { Name = "SUSPENDED", Description = "Curso temporariamente suspenso."},
                new CourseState { Name = "CONCLUDED", Description = "Curso terminado, sem novas inscrições."},
                new CourseState { Name = "ARCHIVED", Description = "Curso arquivado historicamente."}
            };

            dbContext.CourseState.AddRange(courseStates);
            dbContext.SaveChanges();
        }

        private static void PopulateFuncoesDocentes(UniversityDbContext db)
        {
            if (db.CategoriaDocente.Any()) return;

            var funcoes = new List<CategoriaDocente>
            {
                new CategoriaDocente { Nome = "Professor Catedrático" },
                new CategoriaDocente { Nome = "Professor Coordenador " },
                new CategoriaDocente { Nome = "Professor Convidado" },
                new CategoriaDocente { Nome = "Professor Adjunto" },
                new CategoriaDocente { Nome = "Professor Investigador" },
                new CategoriaDocente { Nome = "Assistente" },
                new CategoriaDocente { Nome = "Monitor" }
            };

            db.CategoriaDocente.AddRange(funcoes);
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