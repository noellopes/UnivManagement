using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Models;

namespace UnivManagement.Data
{
    public class SeedData
    {
        internal static void Populate(UniversityDbContext? db)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            PopulateAcademicYears(db);
            PopulateServiceRequestAttachments(db);
            PopulateFuncoesDocentes(db);
            PopulateEstadoPossivel(db);
            PopulateAcademicDegrees(db);
            PopulateCourseStates(db);
            PopulateCourses(db);
            PopulateCountryPhoneCodes(db);
            PopulateNationalities(db);
            PopulateStudents(db);
            PopulateServicosFuncionarios(db);
            PopulateServiceRequestTypes(db);
            PopulateServiceRequestCatalogItems(db);
            PopulateServiceRequestStatuses(db);
            PopulateServiceRequestPriorities(db);
            PopulateFuncionarios(db);
            PopulateServiceRequests(db);
            UCSeeder.Seed(db);
            StudyPlanSeeder.Seed(db);
            StudyPlanYearSeeder.Seed(db);
            PopulateSchoolCalendars(db);
            PopulateSemesters(db);
            PopulateCourseCalendars(db);
            PopulateStudyPlans(db);
            PopulateStudyPlanYears(db);
            PopulateUCs(db);
            PopulateEnrollments(db);
            PopulateInscrCourses(db);
        }

        internal static void PopulateCourses(UniversityDbContext db)
        {
            if (db.Course.Any()) return;

            var ctesp = db.AcademicDegree.First(d => d.Name == "CTeSP");
            var licenciatura = db.AcademicDegree.First(d => d.Name == "Licenciatura");
            var mestrado = db.AcademicDegree.First(d => d.Name == "Mestrado");

            db.Course.AddRange(
                new Course
                {
                    Code = "LEI",
                    Name = "Engenharia Informática",
                    Acronym = "LEI",
                    CreationDate = new DateOnly(2010, 9, 1),
                    Description = "Formação em programação, sistemas, redes e engenharia de software.",
                    AcademicDegreeId = licenciatura.AcademicDegreeId,
                    CourseState = CourseStateEnum.Draft
                },
                new Course
                {
                    Code = "LEMat",
                    Name = "Matemática",
                    Acronym = "LMAT",
                    CreationDate = new DateOnly(2012, 9, 1),
                    Description = "Formação sólida em matemática pura e aplicada.",
                    AcademicDegreeId = licenciatura.AcademicDegreeId,
                    CourseState = CourseStateEnum.Active
                },
                new Course
                {
                    Code = "LEC",
                    Name = "Engenharia Civil",
                    Acronym = "LEC",
                    CreationDate = new DateOnly(2008, 9, 1),
                    Description = "Estruturas, materiais, geotecnia e construção.",
                    AcademicDegreeId = licenciatura.AcademicDegreeId,
                    CourseState = CourseStateEnum.Active
                },
                new Course
                {
                    Code = "LEG",
                    Name = "Gestão",
                    Acronym = "LGES",
                    CreationDate = new DateOnly(2015, 9, 1),
                    Description = "Gestão de empresas, contabilidade e marketing.",
                    AcademicDegreeId = licenciatura.AcademicDegreeId,
                    CourseState = CourseStateEnum.Active
                },
                new Course
                {
                    Code = "MEI",
                    Name = "Engenharia Informática",
                    Acronym = "MEI",
                    CreationDate = new DateOnly(2014, 9, 1),
                    Description = "Especialização em engenharia de software, IA e sistemas distribuídos.",
                    AcademicDegreeId = mestrado.AcademicDegreeId,
                    CourseState = CourseStateEnum.Archived
                },
                new Course
                {
                    Code = "MES",
                    Name = "Engenharia de Software",
                    Acronym = "MES",
                    CreationDate = new DateOnly(2026, 9, 1),
                    Description = "Mestrado em preparação, arranque previsto para 2026/2027.",
                    AcademicDegreeId = mestrado.AcademicDegreeId,
                    CourseState = CourseStateEnum.Suspended
                },
                new Course
                {
                    Code = "TPSI",
                    Name = "Tecnologias e Programação de Sistemas de Informação",
                    Acronym = "TPSI",
                    CreationDate = new DateOnly(2018, 9, 1),
                    Description = "Curso técnico superior profissional em desenvolvimento de software.",
                    AcademicDegreeId = ctesp.AcademicDegreeId,
                    CourseState = CourseStateEnum.Concluded
                },
                new Course
                {
                    Code = "REDES",
                    Name = "Redes e Infraestruturas",
                    Acronym = "CRINF",
                    CreationDate = new DateOnly(2020, 9, 1),
                    Description = "Curso técnico superior profissional em administração de redes.",
                    AcademicDegreeId = ctesp.AcademicDegreeId,
                    CourseState = CourseStateEnum.Active
                }
            );

            db.SaveChanges();
        }

        private static void PopulateAcademicYears(UniversityDbContext db)
        {
            if (db.AcademicYear.Any()) return;

            var academicYears = new List<AcademicYear>
            {
                new AcademicYear { StartYear = 2022, EndYear = 2023 },
                new AcademicYear { StartYear = 2023, EndYear = 2024 },
                new AcademicYear { StartYear = 2024, EndYear = 2025 },
                new AcademicYear { StartYear = 2025, EndYear = 2026 },
                new AcademicYear { StartYear = 2026, EndYear = 2027 },
                new AcademicYear { StartYear = 2027, EndYear = 2028 },
                new AcademicYear { StartYear = 2028, EndYear = 2029 },
                new AcademicYear { StartYear = 2029, EndYear = 2030 },
                new AcademicYear { StartYear = 2030, EndYear = 2031 },
                new AcademicYear { StartYear = 2031, EndYear = 2032 },
                new AcademicYear { StartYear = 2032, EndYear = 2033 },
                new AcademicYear { StartYear = 2033, EndYear = 2034 },
                new AcademicYear { StartYear = 2034, EndYear = 2035 },
                new AcademicYear { StartYear = 2035, EndYear = 2036 },
                new AcademicYear { StartYear = 2036, EndYear = 2037 }
            };

            db.AcademicYear.AddRange(academicYears);
            db.SaveChanges();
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

        private static void PopulateCountryPhoneCodes(UniversityDbContext db)
        {
            if (db.CountryPhoneCode.Any()) return;

            var countryPhoneCodes = new List<CountryPhoneCode>
            {
                // ---------- Países lusófonos ----------
                new CountryPhoneCode { Name = "Portugal",            Code = "+351", Flag = "pt" },
                new CountryPhoneCode { Name = "Brasil",              Code = "+55",  Flag = "br" },
                new CountryPhoneCode { Name = "Angola",              Code = "+244", Flag = "ao" },
                new CountryPhoneCode { Name = "Moçambique",          Code = "+258", Flag = "mz" },
                new CountryPhoneCode { Name = "Cabo Verde",          Code = "+238", Flag = "cv" },
                new CountryPhoneCode { Name = "São Tomé e Príncipe", Code = "+239", Flag = "st" },
                new CountryPhoneCode { Name = "Guiné-Bissau",        Code = "+245", Flag = "gw" },
                new CountryPhoneCode { Name = "Timor-Leste",         Code = "+670", Flag = "tl" },

                // ---------- Europa ----------
                new CountryPhoneCode { Name = "Espanha",             Code = "+34",  Flag = "es" },
                new CountryPhoneCode { Name = "França",              Code = "+33",  Flag = "fr" },
                new CountryPhoneCode { Name = "Alemanha",            Code = "+49",  Flag = "de" },
                new CountryPhoneCode { Name = "Itália",              Code = "+39",  Flag = "it" },
                new CountryPhoneCode { Name = "Reino Unido",         Code = "+44",  Flag = "gb" },
                new CountryPhoneCode { Name = "Irlanda",             Code = "+353", Flag = "ie" },
                new CountryPhoneCode { Name = "Países Baixos",       Code = "+31",  Flag = "nl" },
                new CountryPhoneCode { Name = "Bélgica",             Code = "+32",  Flag = "be" },
                new CountryPhoneCode { Name = "Suíça",               Code = "+41",  Flag = "ch" },
                new CountryPhoneCode { Name = "Áustria",             Code = "+43",  Flag = "at" },
                new CountryPhoneCode { Name = "Polónia",             Code = "+48",  Flag = "pl" },
                new CountryPhoneCode { Name = "Suécia",              Code = "+46",  Flag = "se" },
                new CountryPhoneCode { Name = "Noruega",             Code = "+47",  Flag = "no" },
                new CountryPhoneCode { Name = "Dinamarca",           Code = "+45",  Flag = "dk" },
                new CountryPhoneCode { Name = "Roménia",             Code = "+40",  Flag = "ro" },
                new CountryPhoneCode { Name = "Grécia",              Code = "+30",  Flag = "gr" },
                new CountryPhoneCode { Name = "Rússia",              Code = "+7",   Flag = "ru" },
                new CountryPhoneCode { Name = "Ucrânia",             Code = "+380", Flag = "ua" },

                // ---------- Américas ----------
                new CountryPhoneCode { Name = "Estados Unidos",      Code = "+1",   Flag = "us" },
                new CountryPhoneCode { Name = "Argentina",           Code = "+54",  Flag = "ar" },
                new CountryPhoneCode { Name = "México",              Code = "+52",  Flag = "mx" },
                new CountryPhoneCode { Name = "Colômbia",            Code = "+57",  Flag = "co" },
                new CountryPhoneCode { Name = "Peru",                Code = "+51",  Flag = "pe" },
                new CountryPhoneCode { Name = "Chile",               Code = "+56",  Flag = "cl" },
                new CountryPhoneCode { Name = "Venezuela",           Code = "+58",  Flag = "ve" },
                new CountryPhoneCode { Name = "Uruguai",             Code = "+598", Flag = "uy" },

                // ---------- África ----------
                new CountryPhoneCode { Name = "Marrocos",            Code = "+212", Flag = "ma" },
                new CountryPhoneCode { Name = "África do Sul",       Code = "+27",  Flag = "za" },
                new CountryPhoneCode { Name = "Nigéria",             Code = "+234", Flag = "ng" },
                new CountryPhoneCode { Name = "Quénia",              Code = "+254", Flag = "ke" },

                // ---------- Ásia / Oceânia ----------
                new CountryPhoneCode { Name = "China",               Code = "+86",  Flag = "cn" },
                new CountryPhoneCode { Name = "Japão",               Code = "+81",  Flag = "jp" },
                new CountryPhoneCode { Name = "Índia",               Code = "+91",  Flag = "in" },
                new CountryPhoneCode { Name = "Coreia do Sul",       Code = "+82",  Flag = "kr" },
                new CountryPhoneCode { Name = "Austrália",           Code = "+61",  Flag = "au" },
                new CountryPhoneCode { Name = "Nova Zelândia",       Code = "+64",  Flag = "nz" }
            };

            db.CountryPhoneCode.AddRange(countryPhoneCodes);
            db.SaveChanges();
        }

        private static void PopulateNationalities(UniversityDbContext db)
        {
            if (db.Nationality.Any()) return;

            var nationalities = new List<Nationality>
            {
                // CPLP & Países Lusófonos
                new Nationality { Name = "Portuguesa" },
                new Nationality { Name = "Brasileira" },
                new Nationality { Name = "Angolana" },
                new Nationality { Name = "Moçambicana" },
                new Nationality { Name = "Cabo-verdiana" },
                new Nationality { Name = "São-tomense" },
                new Nationality { Name = "Guineense" },
                new Nationality { Name = "Timorense" },
                new Nationality { Name = "Guinéu-equatoriana" },

                // Europa
                new Nationality { Name = "Espanhola" },
                new Nationality { Name = "Francesa" },
                new Nationality { Name = "Britânica" },
                new Nationality { Name = "Alemã" },
                new Nationality { Name = "Italiana" },
                new Nationality { Name = "Neerlandesa" },
                new Nationality { Name = "Belga" },
                new Nationality { Name = "Suíça" },
                new Nationality { Name = "Austríaca" },
                new Nationality { Name = "Sueca" },
                new Nationality { Name = "Norueguesa" },
                new Nationality { Name = "Dinamarquesa" },
                new Nationality { Name = "Finlandesa" },
                new Nationality { Name = "Irlandesa" },
                new Nationality { Name = "Polaca" },
                new Nationality { Name = "Ucraniana" },
                new Nationality { Name = "Romena" },
                new Nationality { Name = "Grega" },
                new Nationality { Name = "Checa" },
                new Nationality { Name = "Húngara" },
                new Nationality { Name = "Croata" },
                new Nationality { Name = "Sérvia" },
                new Nationality { Name = "Búlgara" },
                new Nationality { Name = "Russa" },
                new Nationality { Name = "Turca" },

                // Américas
                new Nationality { Name = "Norte-americana" },
                new Nationality { Name = "Canadiana" },
                new Nationality { Name = "Mexicana" },
                new Nationality { Name = "Argentina" },
                new Nationality { Name = "Chilena" },
                new Nationality { Name = "Colombiana" },
                new Nationality { Name = "Peruana" },
                new Nationality { Name = "Venezuelana" },
                new Nationality { Name = "Uruguaia" },
                new Nationality { Name = "Paraguaia" },
                new Nationality { Name = "Boliviana" },
                new Nationality { Name = "Equatoriana" },
                new Nationality { Name = "Cubana" },
                new Nationality { Name = "Costa-riquenha" },

                // África
                new Nationality { Name = "Sul-africana" },
                new Nationality { Name = "Marroquina" },
                new Nationality { Name = "Argelina" },
                new Nationality { Name = "Tunisina" },
                new Nationality { Name = "Egípcia" },
                new Nationality { Name = "Nigeriana" },
                new Nationality { Name = "Senegalesa" },
                new Nationality { Name = "Queniana" },
                new Nationality { Name = "Etíope" },
                new Nationality { Name = "Ganesa" },

                // Ásia & Médio Oriente
                new Nationality { Name = "Chinesa" },
                new Nationality { Name = "Japonesa" },
                new Nationality { Name = "Sul-coreana" },
                new Nationality { Name = "Indiana" },
                new Nationality { Name = "Paquistanesa" },
                new Nationality { Name = "Bangladechiana" },
                new Nationality { Name = "Filipina" },
                new Nationality { Name = "Indonésia" },
                new Nationality { Name = "Tailandesa" },
                new Nationality { Name = "Vietnamita" },
                new Nationality { Name = "Malaia" },
                new Nationality { Name = "Israelita" },
                new Nationality { Name = "Libanesa" },
                new Nationality { Name = "Saudita" },
                new Nationality { Name = "Iraniana" },

                // Oceânia
                new Nationality { Name = "Australiana" },
                new Nationality { Name = "Neozelandesa" }
            };

            db.Nationality.AddRange(nationalities);
            db.SaveChanges();
        }

        private static void PopulateStudents(UniversityDbContext db)
        {
            if (db.Student.Any()) return;

            /* Lookups — chaves naturais em vez de IDs mágicos */
            var nac = db.Nationality
                .ToDictionary(n => n.Name, n => n.NationalityId);

            var tel = db.CountryPhoneCode
                .ToDictionary(c => c.Code, c => c.CountryPhoneCodeId);

            var students = new List<Student>
            {
                /* 1000001 */ new Student { NumStudent = "1000001", Name = "Ana Maria Silva Santos",            Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 3, 15),  Street = "Rua das Flores, 12",          Apartment = "3.º Dto",  PostalCode = "1100-585", City = "Lisboa",           Country = "Portugal", NIF = "123456789", Email = "ana.silva@upg.pt",          CountryPhoneCodeId = tel["+351"], Telephone = "912345678" },
                /* 1000002 */ new Student { NumStudent = "1000002", Name = "Bruno Miguel Costa Ferreira",       Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 7, 22),  Street = "Avenida da Liberdade, 45",    Apartment = null,       PostalCode = "4000-322", City = "Porto",            Country = "Portugal", NIF = "987654322", Email = "bruno.costa@upg.pt",        CountryPhoneCodeId = tel["+351"], Telephone = "913456789" },
                /* 1000003 */ new Student { NumStudent = "1000003", Name = "Carla Sofia Mendes Oliveira",       Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2012, 1, 10),  Street = "Praça do Comércio, 3",        Apartment = "Apt 2B",   PostalCode = "3000-300", City = "Coimbra",          Country = "Portugal", NIF = "111222338", Email = "carla.mendes@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "914567890" },
                /* 1000004 */ new Student { NumStudent = "1000004", Name = "David James Johnson Smith",         Gender = "M", NationalityId = nac["Britânica"],  BirthDate = new DateOnly(2001, 11, 5),  Street = "Rua de São Bento, 78",        Apartment = null,       PostalCode = "4700-000", City = "Braga",            Country = "Portugal", NIF = "222333448", Email = "david.johnson@upg.pt",      CountryPhoneCodeId = tel["+44"],  Telephone = "7911123456" },
                /* 1000005 */ new Student { NumStudent = "1000005", Name = "Eva Cristina Rodrigues Almeida",    Gender = "F", NationalityId = nac["Brasileira"], BirthDate = new DateOnly(1998, 9, 30),  Street = "Rua Augusta, 100",            Apartment = "5.º Esq",  PostalCode = "1100-053", City = "Lisboa",           Country = "Portugal", NIF = "333444558", Email = "eva.rodrigues@upg.pt",      CountryPhoneCodeId = tel["+55"],  Telephone = "11987654321" },
                /* 1000006 */ new Student { NumStudent = "1000006", Name = "Pedro Miguel Silva Rodrigues",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 5, 18),  Street = "Rua das Flores, 12",          Apartment = null,       PostalCode = "1100-585", City = "Lisboa",           Country = "Portugal", NIF = "555666492", Email = "pedro.silva@upg.pt",        CountryPhoneCodeId = tel["+351"], Telephone = "912345698" },

                /* 1000007 */ new Student { NumStudent = "1000007", Name = "João Pedro Pereira Sousa",          Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 4, 12),  Street = "Rua do Sol, 8",               Apartment = null,       PostalCode = "3800-000", City = "Aveiro",           Country = "Portugal", NIF = "200000004", Email = "joao.pereira@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "916000001" },
                /* 1000008 */ new Student { NumStudent = "1000008", Name = "Maria Inês Santos Rodrigues",       Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 6, 3),   Street = "Travessa do Carmo, 14",       Apartment = "Fração A", PostalCode = "2900-000", City = "Setúbal",          Country = "Portugal", NIF = "200000012", Email = "maria.santos@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "916000002" },
                /* 1000009 */ new Student { NumStudent = "1000009", Name = "Miguel Ângelo Ferreira Lopes",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 9, 21),  Street = "Rua Nova, 27",                Apartment = null,       PostalCode = "3500-000", City = "Viseu",            Country = "Portugal", NIF = "200000020", Email = "miguel.ferreira@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "916000003" },
                /* 1000010 */ new Student { NumStudent = "1000010", Name = "Sofia Alexandra Oliveira Costa",    Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 1, 8),   Street = "Alameda D. Afonso, 3",        Apartment = "2.º Dto",  PostalCode = "4800-000", City = "Guimarães",        Country = "Portugal", NIF = "200000039", Email = "sofia.oliveira@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "916000004" },
                /* 1000011 */ new Student { NumStudent = "1000011", Name = "Tiago Filipe Almeida Correia",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 11, 30), Street = "Rua das Pedras, 22",          Apartment = null,       PostalCode = "8000-000", City = "Faro",             Country = "Portugal", NIF = "200000047", Email = "tiago.almeida@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "916000005" },
                /* 1000012 */ new Student { NumStudent = "1000012", Name = "Beatriz Mariana Costa Pinheiro",    Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 3, 5),   Street = "Praça Velha, 9",              Apartment = null,       PostalCode = "2400-000", City = "Leiria",           Country = "Portugal", NIF = "200000055", Email = "beatriz.costa@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "916000006" },
                /* 1000013 */ new Student { NumStudent = "1000013", Name = "Ricardo Manuel Rodrigues Nunes",    Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 7, 17),  Street = "Rua da Sé, 55",               Apartment = null,       PostalCode = "7000-000", City = "Évora",            Country = "Portugal", NIF = "200000063", Email = "ricardo.rodrigues@upg.pt",  CountryPhoneCodeId = tel["+351"], Telephone = "916000007" },
                /* 1000014 */ new Student { NumStudent = "1000014", Name = "Inês Filipa Martins Carvalho",      Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2003, 2, 14),  Street = "Rua do Comércio, 18",         Apartment = "Apt 3C",   PostalCode = "2000-000", City = "Santarém",         Country = "Portugal", NIF = "200000071", Email = "ines.martins@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "916000008" },
                /* 1000015 */ new Student { NumStudent = "1000015", Name = "André Luís Sousa Ribeiro",          Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 8, 22),  Street = "Avenida Central, 41",         Apartment = null,       PostalCode = "5000-000", City = "Vila Real",        Country = "Portugal", NIF = "200000080", Email = "andre.sousa@upg.pt",        CountryPhoneCodeId = tel["+351"], Telephone = "916000009" },
                /* 1000016 */ new Student { NumStudent = "1000016", Name = "Mariana Beatriz Fernandes Castro",  Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 12, 9),  Street = "Rua do Carmo, 7",             Apartment = "1.º Esq",  PostalCode = "5300-000", City = "Bragança",         Country = "Portugal", NIF = "200000098", Email = "mariana.fernandes@upg.pt",  CountryPhoneCodeId = tel["+351"], Telephone = "916000010" },

                /* 1000017 */ new Student { NumStudent = "1000017", Name = "Filipe Duarte Gonçalves Mota",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 5, 27),  Street = "Rua Nova do Almada, 30",      Apartment = null,       PostalCode = "6300-000", City = "Guarda",           Country = "Portugal", NIF = "200000101", Email = "filipe.goncalves@upg.pt",   CountryPhoneCodeId = tel["+351"], Telephone = "916000011" },
                /* 1000018 */ new Student { NumStudent = "1000018", Name = "Catarina Raquel Gomes Tavares",     Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 9, 11),  Street = "Largo do Município, 5",       Apartment = null,       PostalCode = "6000-000", City = "Castelo Branco",   Country = "Portugal", NIF = "200000110", Email = "catarina.gomes@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "916000012" },
                /* 1000019 */ new Student { NumStudent = "1000019", Name = "Rui Filipe Lopes Barbosa",          Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 4, 3),   Street = "Rua Direita, 12",             Apartment = "4.º Dto",  PostalCode = "7800-000", City = "Beja",             Country = "Portugal", NIF = "200000128", Email = "rui.lopes@upg.pt",          CountryPhoneCodeId = tel["+351"], Telephone = "916000013" },
                /* 1000020 */ new Student { NumStudent = "1000020", Name = "Joana Margarida Marques Simões",    Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 6, 18),  Street = "Rua da República, 66",        Apartment = null,       PostalCode = "7300-000", City = "Portalegre",       Country = "Portugal", NIF = "200000136", Email = "joana.marques@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "916000014" },
                /* 1000021 */ new Student { NumStudent = "1000021", Name = "Nuno Miguel Alves Figueiredo",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 10, 25), Street = "Avenida dos Combatentes, 19", Apartment = null,       PostalCode = "9000-000", City = "Funchal",          Country = "Portugal", NIF = "200000144", Email = "nuno.alves@upg.pt",         CountryPhoneCodeId = tel["+351"], Telephone = "916000015" },
                /* 1000022 */ new Student { NumStudent = "1000022", Name = "Rita Sofia Ribeiro Matos",          Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2003, 7, 4),   Street = "Rua do Mercado, 33",          Apartment = "Apt 1A",   PostalCode = "9500-000", City = "Ponta Delgada",    Country = "Portugal", NIF = "200000152", Email = "rita.ribeiro@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "916000016" },
                /* 1000023 */ new Student { NumStudent = "1000023", Name = "Diogo André Pinto Azevedo",         Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 11, 14), Street = "Rua da Liberdade, 87",        Apartment = null,       PostalCode = "4900-000", City = "Viana do Castelo", Country = "Portugal", NIF = "200000160", Email = "diogo.pinto@upg.pt",        CountryPhoneCodeId = tel["+351"], Telephone = "916000017" },
                /* 1000024 */ new Student { NumStudent = "1000024", Name = "Teresa Cristina Carvalho Neves",    Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 3, 21),  Street = "Largo da Sé, 2",              Apartment = null,       PostalCode = "4700-000", City = "Braga",            Country = "Portugal", NIF = "200000179", Email = "teresa.carvalho@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "916000018" },
                /* 1000025 */ new Student { NumStudent = "1000025", Name = "Pedro Henrique Teixeira Cardoso",   Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 5, 30),  Street = "Rua de Santa Catarina, 55",   Apartment = "5.º Esq",  PostalCode = "4000-000", City = "Porto",            Country = "Portugal", NIF = "200000187", Email = "pedro.teixeira@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "916000019" },
                /* 1000026 */ new Student { NumStudent = "1000026", Name = "Marta Isabel Moreira Fonseca",      Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 8, 12),  Street = "Avenida da Boavista, 120",    Apartment = null,       PostalCode = "4100-000", City = "Porto",            Country = "Portugal", NIF = "200000195", Email = "marta.moreira@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "916000020" },

                /* 1000027 */ new Student { NumStudent = "1000027", Name = "Luís Carlos Correia Antunes",       Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 2, 27),  Street = "Rua Garrett, 88",             Apartment = null,       PostalCode = "1200-000", City = "Lisboa",           Country = "Portugal", NIF = "200000209", Email = "luis.correia@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "917000001" },
                /* 1000028 */ new Student { NumStudent = "1000028", Name = "Ana Patrícia Mendes Baptista",      Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 7, 9),   Street = "Avenida Almirante Reis, 42",  Apartment = "6.º Dto",  PostalCode = "1150-000", City = "Lisboa",           Country = "Portugal", NIF = "200000217", Email = "ana.mendes@upg.pt",         CountryPhoneCodeId = tel["+351"], Telephone = "917000002" },
                /* 1000029 */ new Student { NumStudent = "1000029", Name = "Carlos Eduardo Nunes Pacheco",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 1, 15),  Street = "Rua do Ouro, 31",             Apartment = null,       PostalCode = "1100-000", City = "Lisboa",           Country = "Portugal", NIF = "200000225", Email = "carlos.nunes@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "917000003" },
                /* 1000030 */ new Student { NumStudent = "1000030", Name = "Patrícia Sofia Soares Marinho",     Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 4, 6),   Street = "Rua Augusta, 200",            Apartment = "Apt 4D",   PostalCode = "1100-000", City = "Lisboa",           Country = "Portugal", NIF = "200000233", Email = "patricia.soares@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "917000004" },
                /* 1000031 */ new Student { NumStudent = "1000031", Name = "António Joaquim Vieira Borges",     Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 6, 22),  Street = "Praça do Município, 14",      Apartment = null,       PostalCode = "1100-000", City = "Lisboa",           Country = "Portugal", NIF = "200000241", Email = "antonio.vieira@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "917000005" },
                /* 1000032 */ new Student { NumStudent = "1000032", Name = "Helena Cristina Monteiro Freitas",  Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 12, 3),  Street = "Travessa do Sol, 8",          Apartment = null,       PostalCode = "2750-000", City = "Cascais",          Country = "Portugal", NIF = "200000250", Email = "helena.monteiro@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "917000006" },
                /* 1000033 */ new Student { NumStudent = "1000033", Name = "Paulo Alexandre Cardoso Queirós",   Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2003, 8, 17),  Street = "Avenida do Mar, 26",          Apartment = "2.º Esq",  PostalCode = "2970-000", City = "Sesimbra",         Country = "Portugal", NIF = "200000268", Email = "paulo.cardoso@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "917000007" },
                /* 1000034 */ new Student { NumStudent = "1000034", Name = "Cláudia Raquel Rocha Vaz",          Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 5, 29),  Street = "Rua das Amoreiras, 11",       Apartment = null,       PostalCode = "2710-000", City = "Sintra",           Country = "Portugal", NIF = "200000276", Email = "claudia.rocha@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "917000008" },
                /* 1000035 */ new Student { NumStudent = "1000035", Name = "Bruno Alexandre Neves Sequeira",    Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 10, 12), Street = "Estrada da Luz, 99",          Apartment = null,       PostalCode = "2780-000", City = "Oeiras",           Country = "Portugal", NIF = "200000284", Email = "bruno.neves@upg.pt",        CountryPhoneCodeId = tel["+351"], Telephone = "917000009" },
                /* 1000036 */ new Student { NumStudent = "1000036", Name = "Sandra Cristina Coelho Lemos",      Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 3, 8),   Street = "Rua dos Navegantes, 45",      Apartment = "3.º Dto",  PostalCode = "2800-000", City = "Almada",           Country = "Portugal", NIF = "200000292", Email = "sandra.coelho@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "917000010" },

                /* 1000037 */ new Student { NumStudent = "1000037", Name = "Hugo Miguel Cruz Fernandes",        Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 9, 19),  Street = "Avenida da República, 22",    Apartment = null,       PostalCode = "2830-000", City = "Barreiro",         Country = "Portugal", NIF = "200000306", Email = "hugo.cruz@upg.pt",          CountryPhoneCodeId = tel["+351"], Telephone = "917000011" },
                /* 1000038 */ new Student { NumStudent = "1000038", Name = "Vera Lúcia Cunha Magalhães",        Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 6, 25),  Street = "Rua do Mercado, 7",           Apartment = null,       PostalCode = "2900-000", City = "Setúbal",          Country = "Portugal", NIF = "200000314", Email = "vera.cunha@upg.pt",         CountryPhoneCodeId = tel["+351"], Telephone = "917000012" },
                /* 1000039 */ new Student { NumStudent = "1000039", Name = "Sérgio Filipe Pires Godinho",       Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 11, 2),  Street = "Largo do Chafariz, 3",        Apartment = "Apt 5B",   PostalCode = "2400-000", City = "Leiria",           Country = "Portugal", NIF = "200000322", Email = "sergio.pires@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "917000013" },
                /* 1000040 */ new Student { NumStudent = "1000040", Name = "Cristina Isabel Ramos Varela",      Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 1, 30),  Street = "Rua da Estação, 68",          Apartment = null,       PostalCode = "3000-000", City = "Coimbra",          Country = "Portugal", NIF = "200000330", Email = "cristina.ramos@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "917000014" },
                /* 1000041 */ new Student { NumStudent = "1000041", Name = "Marco António Reis Bandeira",       Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 7, 7),   Street = "Avenida Sá da Bandeira, 15",  Apartment = null,       PostalCode = "3800-000", City = "Aveiro",           Country = "Portugal", NIF = "200000349", Email = "marco.reis@upg.pt",         CountryPhoneCodeId = tel["+351"], Telephone = "917000015" },
                /* 1000042 */ new Student { NumStudent = "1000042", Name = "Susana Filipa Simões Loureiro",     Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2003, 4, 24),  Street = "Rua do Pinhal, 40",           Apartment = "4.º Esq",  PostalCode = "3500-000", City = "Viseu",            Country = "Portugal", NIF = "200000357", Email = "susana.simoes@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "917000016" },
                /* 1000043 */ new Student { NumStudent = "1000043", Name = "Alexandre José Antunes Salgado",    Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 12, 13), Street = "Praça da República, 11",      Apartment = null,       PostalCode = "4700-000", City = "Braga",            Country = "Portugal", NIF = "200000365", Email = "alexandre.antunes@upg.pt",  CountryPhoneCodeId = tel["+351"], Telephone = "917000017" },
                /* 1000044 */ new Student { NumStudent = "1000044", Name = "Daniela Sofia Matos Gonçalves",     Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 8, 5),   Street = "Rua dos Combatentes, 84",     Apartment = "7.º Dto",  PostalCode = "4800-000", City = "Guimarães",        Country = "Portugal", NIF = "200000373", Email = "daniela.matos@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "917000018" },
                /* 1000045 */ new Student { NumStudent = "1000045", Name = "Gonçalo Duarte Fonseca Cabral",     Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 5, 16),  Street = "Avenida Central, 5",          Apartment = null,       PostalCode = "8000-000", City = "Faro",             Country = "Portugal", NIF = "200000381", Email = "goncalo.fonseca@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "917000019" },
                /* 1000046 */ new Student { NumStudent = "1000046", Name = "Bárbara Raquel Machado Esteves",    Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 2, 21),  Street = "Rua do Carmo, 60",            Apartment = null,       PostalCode = "7000-000", City = "Évora",            Country = "Portugal", NIF = "200000390", Email = "barbara.machado@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "917000020" },

                /* 1000047 */ new Student { NumStudent = "1000047", Name = "Rodrigo Nuno Araújo Teixeira",      Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1999, 3, 29),  Street = "Largo da Matriz, 4",          Apartment = "Apt 6C",   PostalCode = "5300-000", City = "Bragança",         Country = "Portugal", NIF = "200000403", Email = "rodrigo.araujo@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "918000001" },
                /* 1000048 */ new Student { NumStudent = "1000048", Name = "Liliana Andreia Barbosa Faria",     Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 10, 8),  Street = "Rua Nova, 56",                Apartment = null,       PostalCode = "6300-000", City = "Guarda",           Country = "Portugal", NIF = "200000411", Email = "liliana.barbosa@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "918000002" },
                /* 1000049 */ new Student { NumStudent = "1000049", Name = "Fernando Manuel Tavares Abreu",     Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(1998, 6, 12),  Street = "Avenida do Brasil, 12",       Apartment = null,       PostalCode = "6000-000", City = "Castelo Branco",   Country = "Portugal", NIF = "200000420", Email = "fernando.tavares@upg.pt",   CountryPhoneCodeId = tel["+351"], Telephone = "918000003" },
                /* 1000050 */ new Student { NumStudent = "1000050", Name = "Sónia Cristina Campos Ferreira",    Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2002, 1, 4),   Street = "Rua das Flores, 77",          Apartment = "2.º Dto",  PostalCode = "2000-000", City = "Santarém",         Country = "Portugal", NIF = "200000438", Email = "sonia.campos@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "918000004" },
                /* 1000051 */ new Student { NumStudent = "1000051", Name = "Jorge Filipe Baptista Moura",       Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 9, 27),  Street = "Travessa do Rosário, 9",      Apartment = null,       PostalCode = "7800-000", City = "Beja",             Country = "Portugal", NIF = "200000446", Email = "jorge.baptista@upg.pt",     CountryPhoneCodeId = tel["+351"], Telephone = "918000005" },
                /* 1000052 */ new Student { NumStudent = "1000052", Name = "Andreia Filipa Freitas Lourenço",   Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2003, 5, 11),  Street = "Rua do Sol, 30",              Apartment = null,       PostalCode = "7300-000", City = "Portalegre",       Country = "Portugal", NIF = "200000454", Email = "andreia.freitas@upg.pt",    CountryPhoneCodeId = tel["+351"], Telephone = "918000006" },
                /* 1000053 */ new Student { NumStudent = "1000053", Name = "Raquel Sofia Amaral Pessoa",        Gender = "F", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2001, 8, 15),  Street = "Avenida das Descobertas, 27", Apartment = "3.º Esq",  PostalCode = "9000-000", City = "Funchal",          Country = "Portugal", NIF = "200000462", Email = "raquel.amaral@upg.pt",      CountryPhoneCodeId = tel["+351"], Telephone = "918000007" },
                /* 1000054 */ new Student { NumStudent = "1000054", Name = "Simão Pedro Barros Gouveia",        Gender = "M", NationalityId = nac["Portuguesa"], BirthDate = new DateOnly(2000, 11, 23), Street = "Rua Nova, 3",                 Apartment = null,       PostalCode = "9500-000", City = "Ponta Delgada",    Country = "Portugal", NIF = "200000470", Email = "simao.barros@upg.pt",       CountryPhoneCodeId = tel["+351"], Telephone = "918000008" },
                /* 1000055 */ new Student { NumStudent = "1000055", Name = "Elena María García Rodríguez",      Gender = "F", NationalityId = nac["Espanhola"],  BirthDate = new DateOnly(2001, 4, 18),  Street = "Rua de São Bento, 100",       Apartment = null,       PostalCode = "1200-000", City = "Lisboa",           Country = "Portugal", NIF = "200000489", Email = "elena.garcia@upg.pt",       CountryPhoneCodeId = tel["+34"],  Telephone = "612345678" },
                /* 1000056 */ new Student { NumStudent = "1000056", Name = "Lukas Maximilian Meyer Hoffmann",   Gender = "M", NationalityId = nac["Alemã"],      BirthDate = new DateOnly(1999, 12, 6),  Street = "Avenida da Liberdade, 50",    Apartment = null,       PostalCode = "1250-000", City = "Lisboa",           Country = "Portugal", NIF = "200000497", Email = "lukas.meyer@upg.pt",        CountryPhoneCodeId = tel["+49"],  Telephone = "15112345678" }
            };

            db.Student.AddRange(students);
            db.SaveChanges();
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
            if (db.FuncaoDocente.Any()) return;

            var funcoes = new List<FuncaoDocente>
            {
                new FuncaoDocente { Nome = "Professor Catedrático" },
                new FuncaoDocente { Nome = "ProfessorCoordenador " },
                new FuncaoDocente { Nome = "Professor Auxiliar" },
                new FuncaoDocente { Nome = "Assistente" },
                new FuncaoDocente { Nome = "Monitor" }
            };

            db.FuncaoDocente.AddRange(funcoes);
            db.SaveChanges();
        }

        private static void PopulateAcademicDegrees(UniversityDbContext db)
        {
            if (db.AcademicDegree.Any()) return;

            var academicDegrees = new List<AcademicDegree>
            {
                new AcademicDegree { Name = "CTeSP", Level = 5, Description = "Curso Técnico Superior Profissional." },
                new AcademicDegree { Name = "Licenciatura", Level = 6, Description = "Licenciatura." },
                new AcademicDegree { Name = "Mestrado", Level = 7, Description = "Mestrado." },
                new AcademicDegree { Name = "Doutoramento", Level = 8, Description = "Doutoramento."}
            };

            db.AcademicDegree.AddRange(academicDegrees);
            db.SaveChanges();
        }

        private static void PopulateSchoolCalendars(UniversityDbContext db)
        {
            if (db.SchoolCalendar.Any()) return;

            var ay2025_2026 = db.AcademicYear.FirstOrDefault(ay => ay.StartYear == 2025 && ay.EndYear == 2026);
            var ay2026_2027 = db.AcademicYear.FirstOrDefault(ay => ay.StartYear == 2026 && ay.EndYear == 2027);

            if (ay2025_2026 == null || ay2026_2027 == null) return;

            var schoolCalendars = new List<SchoolCalendar>
            {
                // ==================== ANO LETIVO 2025 | 2026 ====================
                new SchoolCalendar { Code = "Cad_CTeSP_Licen_25_26", TotalSemesters = 2, StartDate = new DateOnly(2025, 9, 1), EndDate = new DateOnly(2026, 9, 15), StartInscrPeriod = new DateOnly(2025, 8, 5), EndInscrPeriod = new DateOnly(2025, 8, 30), StartSpecialExam = new DateOnly(2026, 9, 1), EndSpecialExam = new DateOnly(2026, 9, 11), AcademicYearId = ay2025_2026.AcademicYearId},
                new SchoolCalendar { Code = "Cad_Mestrado_25_26", TotalSemesters = 2, StartDate = new DateOnly(2025, 9, 1), EndDate = new DateOnly(2026, 9, 15), StartInscrPeriod = new DateOnly(2025, 8, 5), EndInscrPeriod = new DateOnly(2025, 8, 30), StartSpecialExam = new DateOnly(2026, 9, 1), EndSpecialExam = new DateOnly(2026, 9, 11), AcademicYearId = ay2025_2026.AcademicYearId},
                new SchoolCalendar { Code = "Cad_Doutoramento_25_26", TotalSemesters = 2, StartDate = new DateOnly(2025, 9, 1), EndDate = new DateOnly(2026, 9, 15), StartInscrPeriod = new DateOnly(2025, 8, 5), EndInscrPeriod = new DateOnly(2025, 8, 30), StartSpecialExam = new DateOnly(2026, 9, 1), EndSpecialExam = new DateOnly(2026, 9, 11), AcademicYearId = ay2025_2026.AcademicYearId},

                // ==================== ANO LETIVO 2026 | 2027 ====================
                new SchoolCalendar { Code = "Cad_CTeSP_Licen_26_27", TotalSemesters = 2, StartDate = new DateOnly(2026, 9, 1), EndDate = new DateOnly(2027, 9, 15), StartInscrPeriod = new DateOnly(2026, 8, 5), EndInscrPeriod = new DateOnly(2026, 8, 30), StartSpecialExam = new DateOnly(2027, 9, 1), EndSpecialExam = new DateOnly(2027, 9, 11), AcademicYearId = ay2026_2027.AcademicYearId},
                new SchoolCalendar { Code = "Cad_Mestrado_26_27", TotalSemesters = 2, StartDate = new DateOnly(2026, 9, 1), EndDate = new DateOnly(2027, 9, 15), StartInscrPeriod = new DateOnly(2026, 8, 5), EndInscrPeriod = new DateOnly(2026, 8, 30), StartSpecialExam = new DateOnly(2027, 9, 1), EndSpecialExam = new DateOnly(2027, 9, 11), AcademicYearId = ay2026_2027.AcademicYearId},
                new SchoolCalendar { Code = "Cad_Doutoramento_26_27", TotalSemesters = 2, StartDate = new DateOnly(2026, 9, 1), EndDate = new DateOnly(2027, 9, 15), StartInscrPeriod = new DateOnly(2026, 8, 5), EndInscrPeriod = new DateOnly(2026, 8, 30), StartSpecialExam = new DateOnly(2027, 9, 1), EndSpecialExam = new DateOnly(2027, 9, 11), AcademicYearId = ay2026_2027.AcademicYearId}
            };

            db.SchoolCalendar.AddRange(schoolCalendars);
            db.SaveChanges();
        }

        private static void PopulateSemesters(UniversityDbContext db)
        {
            if (db.Semester.Any()) return;

            var calCTeSP25_26 = db.SchoolCalendar.FirstOrDefault(sc => sc.Code == "Cad_CTeSP_Licen_25_26");
            var calMest25_26 = db.SchoolCalendar.FirstOrDefault(sc => sc.Code == "Cad_Mestrado_25_26");
            var calDout25_26 = db.SchoolCalendar.FirstOrDefault(sc => sc.Code == "Cad_Doutoramento_25_26");

            var calCTeSP26_27 = db.SchoolCalendar.FirstOrDefault(sc => sc.Code == "Cad_CTeSP_Licen_26_27");
            var calMest26_27 = db.SchoolCalendar.FirstOrDefault(sc => sc.Code == "Cad_Mestrado_26_27");
            var calDout26_27 = db.SchoolCalendar.FirstOrDefault(sc => sc.Code == "Cad_Doutoramento_26_27");

            if (calCTeSP25_26 == null || calMest25_26 == null || calDout25_26 == null ||
                calCTeSP26_27 == null || calMest26_27 == null || calDout26_27 == null) return;

            var semesters = new List<Semester>
            {
                // ==================== ANO LETIVO 2025 | 2026 ====================
                new Semester { OrderNum = 1, StartSemester = new DateOnly(2025, 9, 15), EndSemester = new DateOnly(2026, 2, 14), StartFreqExam = new DateOnly(2026, 1, 12), EndFreqExam = new DateOnly(2026, 1, 31), StartResitExam = new DateOnly(2026, 2, 2), EndResitExam = new DateOnly(2026, 2, 14), SchoolCalendarId = calCTeSP25_26.SchoolCalendarId },
                new Semester { OrderNum = 2, StartSemester = new DateOnly(2026, 2, 16), EndSemester = new DateOnly(2026, 7, 18), StartFreqExam = new DateOnly(2026, 6, 8), EndFreqExam = new DateOnly(2026, 6, 27), StartResitExam = new DateOnly(2026, 6, 29), EndResitExam = new DateOnly(2026, 7, 18), SchoolCalendarId = calCTeSP25_26.SchoolCalendarId },

                new Semester { OrderNum = 1, StartSemester = new DateOnly(2025, 9, 15), EndSemester = new DateOnly(2026, 2, 14), StartFreqExam = new DateOnly(2026, 1, 12), EndFreqExam = new DateOnly(2026, 1, 31), StartResitExam = new DateOnly(2026, 2, 2), EndResitExam = new DateOnly(2026, 2, 14), SchoolCalendarId = calMest25_26.SchoolCalendarId },
                new Semester { OrderNum = 2, StartSemester = new DateOnly(2026, 2, 16), EndSemester = new DateOnly(2026, 7, 18), StartFreqExam = new DateOnly(2026, 6, 8), EndFreqExam = new DateOnly(2026, 6, 27), StartResitExam = new DateOnly(2026, 6, 29), EndResitExam = new DateOnly(2026, 7, 18), SchoolCalendarId = calMest25_26.SchoolCalendarId },

                new Semester { OrderNum = 1, StartSemester = new DateOnly(2025, 9, 15), EndSemester = new DateOnly(2026, 2, 14), StartFreqExam = new DateOnly(2026, 1, 12), EndFreqExam = new DateOnly(2026, 1, 31), StartResitExam = new DateOnly(2026, 2, 2), EndResitExam = new DateOnly(2026, 2, 14), SchoolCalendarId = calDout25_26.SchoolCalendarId },
                new Semester { OrderNum = 2, StartSemester = new DateOnly(2026, 2, 16), EndSemester = new DateOnly(2026, 7, 18), StartFreqExam = new DateOnly(2026, 6, 8), EndFreqExam = new DateOnly(2026, 6, 27), StartResitExam = new DateOnly(2026, 6, 29), EndResitExam = new DateOnly(2026, 7, 18), SchoolCalendarId = calDout25_26.SchoolCalendarId },

                // ==================== ANO LETIVO 2026 | 2027 ====================
                new Semester { OrderNum = 1, StartSemester = new DateOnly(2026, 9, 14), EndSemester = new DateOnly(2027, 2, 13), StartFreqExam = new DateOnly(2027, 1, 11), EndFreqExam = new DateOnly(2027, 1, 30), StartResitExam = new DateOnly(2027, 2, 1), EndResitExam = new DateOnly(2027, 2, 13), SchoolCalendarId = calCTeSP26_27.SchoolCalendarId },
                new Semester { OrderNum = 2, StartSemester = new DateOnly(2027, 2, 15), EndSemester = new DateOnly(2027, 7, 17), StartFreqExam = new DateOnly(2027, 6, 7), EndFreqExam = new DateOnly(2027, 6, 26), StartResitExam = new DateOnly(2027, 6, 28), EndResitExam = new DateOnly(2027, 7, 17), SchoolCalendarId = calCTeSP26_27.SchoolCalendarId },

                new Semester { OrderNum = 1, StartSemester = new DateOnly(2026, 9, 14), EndSemester = new DateOnly(2027, 2, 13), StartFreqExam = new DateOnly(2027, 1, 11), EndFreqExam = new DateOnly(2027, 1, 30), StartResitExam = new DateOnly(2027, 2, 1), EndResitExam = new DateOnly(2027, 2, 13), SchoolCalendarId = calMest26_27.SchoolCalendarId },
                new Semester { OrderNum = 2, StartSemester = new DateOnly(2027, 2, 15), EndSemester = new DateOnly(2027, 7, 17), StartFreqExam = new DateOnly(2027, 6, 7), EndFreqExam = new DateOnly(2027, 6, 26), StartResitExam = new DateOnly(2027, 6, 28), EndResitExam = new DateOnly(2027, 7, 17), SchoolCalendarId = calMest26_27.SchoolCalendarId },

                new Semester { OrderNum = 1, StartSemester = new DateOnly(2026, 9, 14), EndSemester = new DateOnly(2027, 2, 13), StartFreqExam = new DateOnly(2027, 1, 11), EndFreqExam = new DateOnly(2027, 1, 30), StartResitExam = new DateOnly(2027, 2, 1), EndResitExam = new DateOnly(2027, 2, 13), SchoolCalendarId = calDout26_27.SchoolCalendarId },
                new Semester { OrderNum = 2, StartSemester = new DateOnly(2027, 2, 15), EndSemester = new DateOnly(2027, 7, 17), StartFreqExam = new DateOnly(2027, 6, 7), EndFreqExam = new DateOnly(2027, 6, 26), StartResitExam = new DateOnly(2027, 6, 28), EndResitExam = new DateOnly(2027, 7, 17), SchoolCalendarId = calDout26_27.SchoolCalendarId }
            };

            db.Semester.AddRange(semesters);
            db.SaveChanges();
        }

        private static void PopulateCourseCalendars(UniversityDbContext db)
        {
            if (db.CourseCalendar.Any()) return;

            var courses = db.Course.ToDictionary(c => c.Code, c => c.CourseId);
            var cals = db.SchoolCalendar.ToDictionary(sc => sc.Code, sc => sc.SchoolCalendarId);

            db.CourseCalendar.AddRange(
                new CourseCalendar { CourseId = courses["LEI"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"] },
                new CourseCalendar { CourseId = courses["LEMat"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"] },
                new CourseCalendar { CourseId = courses["LEC"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"] },
                new CourseCalendar { CourseId = courses["LEG"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"] },
                new CourseCalendar { CourseId = courses["TPSI"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"] },
                new CourseCalendar { CourseId = courses["REDES"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"] },
                new CourseCalendar { CourseId = courses["MEI"], SchoolCalendarId = cals["Cad_Mestrado_25_26"] },
                new CourseCalendar { CourseId = courses["MES"], SchoolCalendarId = cals["Cad_Mestrado_25_26"] },
                new CourseCalendar { CourseId = courses["LEI"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"] },
                new CourseCalendar { CourseId = courses["LEMat"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"] },
                new CourseCalendar { CourseId = courses["LEC"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"] },
                new CourseCalendar { CourseId = courses["LEG"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"] },
                new CourseCalendar { CourseId = courses["TPSI"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"] },
                new CourseCalendar { CourseId = courses["REDES"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"] },
                new CourseCalendar { CourseId = courses["MEI"], SchoolCalendarId = cals["Cad_Mestrado_26_27"] },
                new CourseCalendar { CourseId = courses["MES"], SchoolCalendarId = cals["Cad_Mestrado_26_27"] }
            );
            db.SaveChanges();
        }

        private static void PopulateStudyPlans(UniversityDbContext db)
        {
            if (db.StudyPlan.Any()) return;

            var courses = db.Course.ToDictionary(c => c.Code, c => c.CourseId);

            db.StudyPlan.AddRange(
                new StudyPlan { Code = "LEI2025", CourseId = courses["LEI"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 3, EctsTotal = 180 },
                new StudyPlan { Code = "LEMAT2025", CourseId = courses["LEMat"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 3, EctsTotal = 180 },
                new StudyPlan { Code = "LEC2025", CourseId = courses["LEC"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 3, EctsTotal = 180 },
                new StudyPlan { Code = "LEG2025", CourseId = courses["LEG"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 3, EctsTotal = 180 },
                new StudyPlan { Code = "MEI2025", CourseId = courses["MEI"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 2, EctsTotal = 120 },
                new StudyPlan { Code = "TPSI2025", CourseId = courses["TPSI"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 2, EctsTotal = 120 },
                new StudyPlan { Code = "REDES2025", CourseId = courses["REDES"], CreationDate = new DateOnly(2025, 6, 1), StartVigor = 2025, EndVigor = 2035, NumYears = 2, EctsTotal = 120 }
            );
            db.SaveChanges();
        }

        private static void PopulateStudyPlanYears(UniversityDbContext db)
        {
            if (db.StudyPlanYear.Any()) return;

            var plans = db.StudyPlan.ToDictionary(p => p.Code, p => p.StudyPlanId);

            db.StudyPlanYear.AddRange(
                new StudyPlanYear { StudyPlanId = plans["LEI2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["LEI2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 36 },
                new StudyPlanYear { StudyPlanId = plans["LEI2025"], NumYear = 3, ECTSTotalYear = 60, MinECTS = 96 },
                new StudyPlanYear { StudyPlanId = plans["LEMAT2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["LEMAT2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 36 },
                new StudyPlanYear { StudyPlanId = plans["LEMAT2025"], NumYear = 3, ECTSTotalYear = 60, MinECTS = 96 },
                new StudyPlanYear { StudyPlanId = plans["LEC2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["LEC2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 36 },
                new StudyPlanYear { StudyPlanId = plans["LEC2025"], NumYear = 3, ECTSTotalYear = 60, MinECTS = 96 },
                new StudyPlanYear { StudyPlanId = plans["LEG2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["LEG2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 36 },
                new StudyPlanYear { StudyPlanId = plans["LEG2025"], NumYear = 3, ECTSTotalYear = 60, MinECTS = 96 },
                new StudyPlanYear { StudyPlanId = plans["MEI2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["MEI2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 30 },
                new StudyPlanYear { StudyPlanId = plans["TPSI2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["TPSI2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 30 },
                new StudyPlanYear { StudyPlanId = plans["REDES2025"], NumYear = 1, ECTSTotalYear = 60, MinECTS = 0 },
                new StudyPlanYear { StudyPlanId = plans["REDES2025"], NumYear = 2, ECTSTotalYear = 60, MinECTS = 30 }
            );
            db.SaveChanges();
        }

        internal static void PopulateUCs(UniversityDbContext db)
        {
            if (db.UC.Any()) return;

            var lei = db.StudyPlan.FirstOrDefault(p => p.Code == "LEI2025")?.StudyPlanId;

            db.UC.AddRange(
                new UC { Code = "PROG01", Name = "Programação I", Acronym = "PROG1", Description = "Introdução à programação imperativa.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 1, StudyPlanId = lei },
                new UC { Code = "MAT01", Name = "Análise Matemática", Acronym = "AMAT", Description = "Cálculo diferencial e integral.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 1, StudyPlanId = lei },
                new UC { Code = "MAT02", Name = "Álgebra Linear", Acronym = "ALIN", Description = "Matrizes, sistemas lineares e espaços vetoriais.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 1, StudyPlanId = lei },
                new UC { Code = "PROG02", Name = "Programação II", Acronym = "PROG2", Description = "Programação orientada a objetos e estruturas de dados.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 2, StudyPlanId = lei },
                new UC { Code = "EST01", Name = "Estatística", Acronym = "EST", Description = "Probabilidade, inferência estatística e amostragem.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 2, StudyPlanId = lei },
                new UC { Code = "BD01", Name = "Bases de Dados", Acronym = "BD", Description = "Modelação relacional, SQL e normalização.", ValueECTS = 6, NumHours = 60, Year = 2, Semester = 1, StudyPlanId = lei },
                new UC { Code = "SO01", Name = "Sistemas Operativos", Acronym = "SO", Description = "Processos, threads, memória e sistemas de ficheiros.", ValueECTS = 6, NumHours = 60, Year = 2, Semester = 1, StudyPlanId = lei },
                new UC { Code = "RC01", Name = "Redes de Computadores", Acronym = "RC", Description = "Modelo OSI/TCP-IP, routing e switching.", ValueECTS = 6, NumHours = 60, Year = 2, Semester = 2, StudyPlanId = lei },
                new UC { Code = "ES01", Name = "Engenharia de Software", Acronym = "ES", Description = "Ciclo de vida, requisitos, arquitetura e testes.", ValueECTS = 6, NumHours = 60, Year = 2, Semester = 2, StudyPlanId = lei },
                new UC { Code = "IA01", Name = "Inteligência Artificial", Acronym = "IA", Description = "Pesquisa, representação do conhecimento e ML.", ValueECTS = 6, NumHours = 60, Year = 3, Semester = 1, StudyPlanId = lei },
                new UC { Code = "SEG01", Name = "Segurança Informática", Acronym = "SEG", Description = "Criptografia, autenticação e segurança de aplicações.", ValueECTS = 6, NumHours = 60, Year = 3, Semester = 1, StudyPlanId = lei },
                new UC { Code = "PDM01", Name = "Programação para Dispositivos Móveis", Acronym = "PDM", Description = "Desenvolvimento de aplicações móveis.", ValueECTS = 6, NumHours = 60, Year = 3, Semester = 2, StudyPlanId = lei },
                // UCs sem plano (StudyPlanId = null) para aparecerem logo na dropdown do StudyPlans/Create e Edit
                new UC { Code = "IHC01", Name = "Interação Humano-Computador", Acronym = "IHC", Description = "Usabilidade e desenho de interfaces.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 1, StudyPlanId = null },
                new UC { Code = "SD01", Name = "Sistemas Distribuídos", Acronym = "SD", Description = "Concorrência, RPC e arquiteturas distribuídas.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 1, StudyPlanId = null },
                new UC { Code = "WEB01", Name = "Desenvolvimento Web", Acronym = "WEB", Description = "Aplicações web modernas e APIs REST.", ValueECTS = 6, NumHours = 60, Year = 1, Semester = 1, StudyPlanId = null }
            );
            db.SaveChanges();
        }


        private static void PopulateEnrollments(UniversityDbContext db)
        {
            if (db.Enrollment.Any()) return;

            var students = db.Student.ToDictionary(s => s.NumStudent, s => s.StudentId);
            var plans = db.StudyPlan.ToDictionary(p => p.Code, p => p.StudyPlanId);

            if (!students.Any() || !plans.Any()) return;

            var enrollments = new List<Enrollment>
        {
        // ==================== LEI2025 ====================
        new Enrollment { StudentId = students["1000001"], StudyPlanId = plans["LEI2025"],   DateInscr = new DateOnly(2025, 9, 10), DateGrad = null,                         SumECTS = 60,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000002"], StudyPlanId = plans["LEI2025"],   DateInscr = new DateOnly(2025, 9, 11), DateGrad = null,                         SumECTS = 48,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000003"], StudyPlanId = plans["LEI2025"],   DateInscr = new DateOnly(2024, 9, 12), DateGrad = null,                         SumECTS = 18,  StateEnrollment = EnrollmentState.Suspensa },

        // ==================== LEMAT2025 ====================
        new Enrollment { StudentId = students["1000004"], StudyPlanId = plans["LEMAT2025"], DateInscr = new DateOnly(2025, 9, 12), DateGrad = null,                         SumECTS = 60,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000005"], StudyPlanId = plans["LEMAT2025"], DateInscr = new DateOnly(2023, 9, 10), DateGrad = new DateOnly(2026, 7, 15),    SumECTS = 180, StateEnrollment = EnrollmentState.Concluida },

        // ==================== LEC2025 ====================
        new Enrollment { StudentId = students["1000006"], StudyPlanId = plans["LEC2025"],   DateInscr = new DateOnly(2025, 9, 15), DateGrad = null,                         SumECTS = 36,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000007"], StudyPlanId = plans["LEC2025"],   DateInscr = new DateOnly(2024, 9, 14), DateGrad = null,                         SumECTS = 12,  StateEnrollment = EnrollmentState.Desistente },

        // ==================== LEG2025 ====================
        new Enrollment { StudentId = students["1000008"], StudyPlanId = plans["LEG2025"],   DateInscr = new DateOnly(2025, 9, 16), DateGrad = null,                         SumECTS = 54,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000009"], StudyPlanId = plans["LEG2025"],   DateInscr = new DateOnly(2025, 9, 18), DateGrad = null,                         SumECTS = 0,   StateEnrollment = EnrollmentState.Pendente },

        // ==================== MEI2025 ====================
        new Enrollment { StudentId = students["1000010"], StudyPlanId = plans["MEI2025"],   DateInscr = new DateOnly(2025, 9, 20), DateGrad = null,                         SumECTS = 60,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000011"], StudyPlanId = plans["MEI2025"],   DateInscr = new DateOnly(2024, 9, 10), DateGrad = new DateOnly(2026, 7, 18),    SumECTS = 120, StateEnrollment = EnrollmentState.Concluida },

        // ==================== TPSI2025 ====================
        new Enrollment { StudentId = students["1000012"], StudyPlanId = plans["TPSI2025"],  DateInscr = new DateOnly(2025, 9, 11), DateGrad = null,                         SumECTS = 60,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000013"], StudyPlanId = plans["TPSI2025"],  DateInscr = new DateOnly(2024, 9, 9),  DateGrad = null,                         SumECTS = 30,  StateEnrollment = EnrollmentState.AguardaRenovação },

        // ==================== REDES2025 ====================
        new Enrollment { StudentId = students["1000014"], StudyPlanId = plans["REDES2025"], DateInscr = new DateOnly(2025, 9, 13), DateGrad = null,                         SumECTS = 42,  StateEnrollment = EnrollmentState.Ativa },
        new Enrollment { StudentId = students["1000015"], StudyPlanId = plans["REDES2025"], DateInscr = new DateOnly(2024, 9, 15), DateGrad = null,                         SumECTS = 6,   StateEnrollment = EnrollmentState.Cancelada }
        };

            db.Enrollment.AddRange(enrollments);
            db.SaveChanges();
        }


        private static void PopulateInscrCourses(UniversityDbContext db)
        {
            if (db.InscrCourse.Any()) return;

            var enrollments = db.Enrollment
                .Include(e => e.Student)
                .ToDictionary(e => e.Student.NumStudent, e => e.EnrollmentId);

            var cals = db.SchoolCalendar
                .ToDictionary(sc => sc.Code, sc => sc.SchoolCalendarId);

            if (!enrollments.Any() || !cals.Any()) return;

            var inscrCourses = new List<InscrCourse>
        {
        new InscrCourse { EnrollmentId = enrollments["1000001"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"], YearCourse = 2, DateInscr = new DateOnly(2026, 8, 10), FeePaid = true,  StateInscrCourse = InscrCourseState.Ativa,            TypeInscrCourse = InscrCourseType.Renovacao },
        new InscrCourse { EnrollmentId = enrollments["1000002"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"], YearCourse = 1, DateInscr = new DateOnly(2025, 8, 12), FeePaid = true,  StateInscrCourse = InscrCourseState.Ativa,            TypeInscrCourse = InscrCourseType.Inicial },
        new InscrCourse { EnrollmentId = enrollments["1000004"], SchoolCalendarId = cals["Cad_CTeSP_Licen_26_27"], YearCourse = 2, DateInscr = new DateOnly(2026, 8, 18), FeePaid = false, StateInscrCourse = InscrCourseState.Pendente,         TypeInscrCourse = InscrCourseType.Renovacao },
        new InscrCourse { EnrollmentId = enrollments["1000005"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"], YearCourse = 3, DateInscr = new DateOnly(2025, 8, 8),  FeePaid = true,  StateInscrCourse = InscrCourseState.Concluida,        TypeInscrCourse = InscrCourseType.Renovacao },
        new InscrCourse { EnrollmentId = enrollments["1000006"], SchoolCalendarId = cals["Cad_CTeSP_Licen_25_26"], YearCourse = 1, DateInscr = new DateOnly(2025, 8, 20), FeePaid = true,  StateInscrCourse = InscrCourseState.AguardaRenovacao, TypeInscrCourse = InscrCourseType.Inicial },
        new InscrCourse { EnrollmentId = enrollments["1000010"], SchoolCalendarId = cals["Cad_Mestrado_26_27"],    YearCourse = 2, DateInscr = new DateOnly(2026, 8, 14), FeePaid = true,  StateInscrCourse = InscrCourseState.Ativa,            TypeInscrCourse = InscrCourseType.Renovacao },
        new InscrCourse { EnrollmentId = enrollments["1000011"], SchoolCalendarId = cals["Cad_Mestrado_25_26"],    YearCourse = 2, DateInscr = new DateOnly(2025, 8, 11), FeePaid = true,  StateInscrCourse = InscrCourseState.Concluida,        TypeInscrCourse = InscrCourseType.Renovacao }
        };

            db.InscrCourse.AddRange(inscrCourses);
            db.SaveChanges();
        }


    }
}