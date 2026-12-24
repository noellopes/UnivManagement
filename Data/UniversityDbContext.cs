using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.Models.AcademicManagement;

namespace UnivManagement.Data
{
    public class UniversityDbContext(DbContextOptions<UniversityDbContext> options) : DbContext(options)
    {
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // AcademicYear: impedir anos letivos duplicados (StartYear + EndYear)
            modelBuilder.Entity<AcademicYear>()
                .HasIndex(ay => new { ay.StartYear, ay.EndYear })
                .IsUnique();

            // Biblioteca: impedir associações duplicadas entre obras e autores
            modelBuilder.Entity<ObraAutor>()
                .HasIndex(la => new { la.ObraId, la.AutorId })
                .IsUnique();

            // ServiceRequestType: two request types cannot have the same name
            modelBuilder.Entity<Models.ServiceRequestType>()
                .HasIndex(t => t.Name)
                .IsUnique();

            // ServiceRequestStatus: two statuses cannot have the same name
            modelBuilder.Entity<Models.ServiceRequestStatus>()
                .HasIndex(s => s.Name)
                .IsUnique();

            // ServiceRequest: a type or status that is used by a request cannot be deleted
            modelBuilder.Entity<Models.ServiceRequest>()
                .HasOne(r => r.Type)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.ServiceRequest>()
                .HasOne(r => r.Status)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // ServiceRequestAttachment: a request cannot have two attachments with the same file name
            modelBuilder.Entity<Models.ServiceRequestAttachment>()
                .HasIndex(a => new { a.ServiceRequestId, a.FileName })
                .IsUnique();

            // ServiceRequestAttachment: when a request is deleted, its attachments are deleted with it
            modelBuilder.Entity<Models.ServiceRequestAttachment>()
                .HasOne(a => a.ServiceRequest)
                .WithMany()
                .OnDelete(DeleteBehavior.Cascade);
            // ServiceRequestHistory: the history belongs to its request and is deleted with it
            modelBuilder.Entity<Models.ServiceRequestHistory>()
                .HasOne(h => h.ServiceRequest)
                .WithMany()
                .OnDelete(DeleteBehavior.Cascade);

            // ServiceRequestHistory: a status that appears in the history cannot be deleted
            modelBuilder.Entity<Models.ServiceRequestHistory>()
                .HasOne(h => h.OldStatus)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.ServiceRequestHistory>()
                .HasOne(h => h.NewStatus)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            // ServiceRequestCatalogItem: two services cannot have the same name
            modelBuilder.Entity<Models.ServiceRequestCatalogItem>()
                .HasIndex(c => c.Name)
                .IsUnique();

            // ServiceRequestCatalogItem: a type that is used by a service cannot be deleted
            modelBuilder.Entity<Models.ServiceRequestCatalogItem>()
                .HasOne(c => c.Type)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            // ServiceRequestPriority: two priorities cannot have the same name
            modelBuilder.Entity<Models.ServiceRequestPriority>()
                .HasIndex(p => p.Name)
                .IsUnique();

            // ServiceRequestPriority: two priorities cannot have the same level
            modelBuilder.Entity<Models.ServiceRequestPriority>()
                .HasIndex(p => p.Level)
                .IsUnique();

            // Student: atributo NumStudent é único:
            modelBuilder.Entity<Models.AcademicManagement.Student>()
                .HasIndex(u => u.NumStudent)
                .IsUnique();

            // Student: atributo NIF é único:
            modelBuilder.Entity<Models.AcademicManagement.Student>()
                .HasIndex(u => u.NIF)
                .IsUnique();

            // Student: atributo Email é único:
            modelBuilder.Entity<Models.AcademicManagement.Student>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Student: atributo Telephone é único:
            modelBuilder.Entity<Models.AcademicManagement.Student>()
                .HasIndex(u => u.Telephone)
                .IsUnique();

            // AccommodationContract: relação com ContractStatus sem eliminação em cascata:
            modelBuilder.Entity<Models.AccommodationManagement.AccommodationContract>()
                .HasOne(c => c.Status)
                .WithMany(s => s.AccommodationContracts)
                .HasForeignKey(c => c.ContractStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // AccommodationContract: precisão dos valores monetários:
            modelBuilder.Entity<Models.AccommodationManagement.AccommodationContract>()
                .Property(c => c.MonthlyRent)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Models.AccommodationManagement.AccommodationContract>()
                .Property(c => c.Deposit)
                .HasPrecision(10, 2);

            // ContractStatus: atributo Name é único e dados iniciais (seed):
            modelBuilder.Entity<Models.AccommodationManagement.ContractStatus>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<Models.AccommodationManagement.ContractStatus>().HasData(
                new Models.AccommodationManagement.ContractStatus { ContractStatusId = 1, Name = "Pendente" },
                new Models.AccommodationManagement.ContractStatus { ContractStatusId = 2, Name = "Ativo" },
                new Models.AccommodationManagement.ContractStatus { ContractStatusId = 3, Name = "Terminado" },
                new Models.AccommodationManagement.ContractStatus { ContractStatusId = 4, Name = "Expirado" });

            // Room: número único por residência:
            modelBuilder.Entity<Models.AccommodationManagement.Room>()
                .HasIndex(r => new { r.ResidenceId, r.Number })
                .IsUnique();

            // indica que o atributo Code é único na tabela Course:
            modelBuilder.Entity<Models.AcademicManagement.Course>()
                .HasIndex(c => c.Code)
                .IsUnique();

            // Evita duplicados de graus academicos na tabela AcademicDegree
            modelBuilder.Entity<Models.AcademicManagement.AcademicDegree>()
                .HasIndex(a => a.Name)
                .IsUnique();


            // StateInscCourse: cada estado tem unico nome
            modelBuilder.Entity<StateInscCourse>()
                .HasIndex(s => s.Name)
                .IsUnique();

            // CourseState: Name do tipo curso é único
            modelBuilder.Entity<Models.AcademicManagement.CourseState>()
                .HasIndex(cs => cs.Name)
                .IsUnique();

            // SchoolCalendar: Code is unique
            modelBuilder.Entity<Models.AcademicManagement.SchoolCalendar>()
                .HasIndex(c => new { c.Code })
                .IsUnique();

            // StateInscrUc: cada estado de uma inscrição de UC é unico
            modelBuilder.Entity<StateInscrUc>()
                .HasIndex(s => s.Name)
                .IsUnique();


            modelBuilder.Entity<InscrUC>()
                .Property(i => i.Grade)
                .HasPrecision(4, 2);

            // ApplicationStatusHistory: prevent deleting an application that already has status history
            modelBuilder.Entity<Models.AccommodationManagement.ApplicationStatusHistory>()
                    .HasOne(h => h.AccommodationApplication)
                    .WithMany()
                    .HasForeignKey(h => h.AccommodationApplicationId)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.ApplyConfiguration(new StudyPlanConfiguration());
            modelBuilder.ApplyConfiguration(new StudyPlanYearConfiguration());
            modelBuilder.ApplyConfiguration(new UCConfiguration());

            ConfigureAcademicManagementDeleteBehavior(modelBuilder);

            // name unico para cada código de país (CountryPhoneCode):
            modelBuilder.Entity<Models.AcademicManagement.CountryPhoneCode>()
                .HasIndex(c => c.Name)
                .IsUnique();

            // code unico para cada código de país (CountryPhoneCode):
            modelBuilder.Entity<Models.AcademicManagement.CountryPhoneCode>()
                .HasIndex(c => c.Code)
                .IsUnique();

            // Nationality: Name is unique
            modelBuilder.Entity<Models.AcademicManagement.Nationality>()
                .HasIndex(n => n.Name)
                .IsUnique();

            /* ============================================================
             * Uma nacionalidade usada por um aluno NÃO pode ser apagada
             * ============================================================ */
            modelBuilder.Entity<Models.AcademicManagement.Student>()
                .HasOne(s => s.Nationality)
                .WithMany()
                .HasForeignKey(s => s.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);

            /* ============================================================
             * Um indicativo usado por um aluno NÃO pode ser apagado
             * ============================================================ */
            modelBuilder.Entity<Models.AcademicManagement.Student>()
                .HasOne(s => s.CountryPhoneCode)
                .WithMany()
                .HasForeignKey(s => s.CountryPhoneCodeId)
                .OnDelete(DeleteBehavior.Restrict);



            // SchoolCalendar: o código do calendário é único
            modelBuilder.Entity<SchoolCalendar>()
                .HasIndex(sc => sc.Code)
                .IsUnique();

            // SchoolCalendar: impedir apagar um Ano Letivo que já tenha calendários associados
            modelBuilder.Entity<SchoolCalendar>()
                .HasOne(sc => sc.AcademicYear)
                .WithMany()
                .HasForeignKey(sc => sc.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);



            // Semester: não pode haver dois semestres com o mesmo OrderNum no mesmo Calendário Escolar
            modelBuilder.Entity<Semester>()
                .HasIndex(s => new { s.SchoolCalendarId, s.OrderNum })
                .IsUnique();

            // Semester: impedir apagar um Calendário Escolar que já tenha semestres associados
            modelBuilder.Entity<Semester>()
                .HasOne(s => s.SchoolCalendar)
                .WithMany()
                .HasForeignKey(s => s.SchoolCalendarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Nationality: Name is unique
            modelBuilder.Entity<Models.AcademicManagement.Nationality>()
                .HasIndex(n => n.Name)
                .IsUnique();


        }

        private static void ConfigureAcademicManagementDeleteBehavior(ModelBuilder modelBuilder) {
            // UC is independent: deleting a StudyPlan leaves his UCs orphaned:
            modelBuilder.Entity<Models.AcademicManagement.UC>()
                .HasOne(u => u.StudyPlan)
                .WithMany()
                .HasForeignKey(u => u.StudyPlanId)
                .OnDelete(DeleteBehavior.SetNull);

            // Deleting a Course is prohibited if it has at least one StudyPlan:
            modelBuilder.Entity<Models.AcademicManagement.StudyPlan>()
                .HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Deleting a StudyPlan also deletes its year rows:
            modelBuilder.Entity<Models.AcademicManagement.StudyPlanYear>()
                .HasOne(y => y.StudyPlan)
                .WithMany()
                .HasForeignKey(y => y.StudyPlanId)
                .OnDelete(DeleteBehavior.Cascade);


            // Enrollment: impedir apagar um Student que já tenha matrículas
            modelBuilder.Entity<Models.AcademicManagement.Enrollment>()
                .HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enrollment: impedir apagar um StudyPlan que já tenha matrículas
            modelBuilder.Entity<Models.AcademicManagement.Enrollment>()
                .HasOne(e => e.StudyPlan)
                .WithMany()
                .HasForeignKey(e => e.StudyPlanId)
                .OnDelete(DeleteBehavior.Restrict);


            // InscrCourse: impedir apagar uma matrícula que já tenha inscrições anuais
            modelBuilder.Entity<Models.AcademicManagement.InscrCourse>()
                .HasOne(i => i.Enrollment)
                .WithMany(e => e.InscrCourses)
                .HasForeignKey(i => i.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // InscrCourse: impedir apagar um calendário escolar que já tenha inscrições anuais
            modelBuilder.Entity<Models.AcademicManagement.InscrCourse>()
                .HasOne(i => i.SchoolCalendar)
                .WithMany()
                .HasForeignKey(i => i.SchoolCalendarId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public DbSet<Obra> Obras { get; set; } = default!;
        public DbSet<TipoObra> Tipos { get; set;  } = default!;
        public DbSet<Exemplar> Exemplares { get; set; } = default!;
        public DbSet<Autor> Autores { get; set; } = default!;
        public DbSet<ObraAutor> ObrasAutores { get; set; } = default!;     
        public DbSet<UnivManagement.Models.ReservaSala> Reserva { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestType> ServiceRequestTypes { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestStatus> ServiceRequestStatuses { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequest> ServiceRequests { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestAttachment> ServiceRequestAttachments { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestHistory> ServiceRequestHistories { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestAssignment> ServiceRequestAssignments { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestComment> ServiceRequestComments { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestCatalogItem> ServiceRequestCatalogItems { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServiceRequestPriority> ServiceRequestPriorities { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.Student> Student { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.AcademicYear> AcademicYear { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.UC> UC { get; set; } = default!;
        public DbSet<Refeicao> Refeicoes { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<TipoRefeicao> TiposRefeicao { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.StayRecord> StayRecord { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.AccommodationPayment> AccommodationPayment { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.AccommodationContract> AccommodationContract { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.ContractStatus> ContractStatus { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.ApplicationStatusHistory> ApplicationStatusHistory { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.AccommodationApplication> AccommodationApplication { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.Room> Room { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.SchoolCalendar> SchoolCalendar { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.Course> Course { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.InscrUC> InscrUC { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.InscrCourse> InscrCourse { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StudyPlan> StudyPlan { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StudyPlanYear> StudyPlanYear { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.AcademicDegree> AcademicDegree { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.Nationality> Nationality { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServicoFuncionario> ServicoFuncionario { get; set; } = default!;
        public DbSet<PossibleStatus> PossibleStatus { get; set; } = default!;
        public DbSet<UnivManagement.Models.Funcionario> Funcionario { get; set; } = default!;      
        public DbSet<UnivManagement.Models.Convidado> Convidado { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.CourseState> CourseState { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StateInscCourse> StateInscCourse { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StateInscrUc> StateInscrUc { get; set; } = default!;  
        public DbSet<UnivManagement.Models.AcademicManagement.CourseCalendar> CourseCalendar { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.Semester> Semester { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.CountryPhoneCode> CountryPhoneCode { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.Enrollment> Enrollment { get; set; } = default!;
        public DbSet<AntigoAluno> AntigosAlunos { get; set; }
        public DbSet<Carreira> Carreiras { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Empregador> Empregadores { get; set; }
        public DbSet<Oferta> Ofertas { get; set; }
        public DbSet<Candidatura> Candidaturas { get; set; }
        public DbSet<Estagio> Estagios { get; set; }
        public DbSet<GestorEstagio> GestoresEstagio { get; set; }
        public DbSet<OrientadorEstagio> OrientadoresEstagio { get; set; }
        public DbSet<Avaliacao> Avaliacoes { get; set; }
        public DbSet<RelatorioEstagio> RelatoriosEstagio { get; set; }        
        public DbSet<EstadoPossivel> EstadoPossivel { get; set; } = default!;
        public DbSet<UnivManagement.Models.HorarioAtendimento> HorarioAtendimento { get; set; } = default!;
        public DbSet<UnivManagement.Models.AtribuicaoDocente> AtribuicaoDocente { get; set; } = default!;
        public DbSet<UnivManagement.Models.FuncaoDocente> FuncaoDocente { get; set; } = default!;
    }
}
