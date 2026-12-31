using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Models.AccommodationManagement;

namespace UnivManagement.Data
{
    public class UniversityDbContext(DbContextOptions<UniversityDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            // Indica que o atributo code é unico, não podendo haver duas UCs com o mesmo código:
            modelBuilder.Entity<Models.AcademicManagement.UC>()
                .HasIndex(u => u.Code)
                .IsUnique();


            // indica que o atributo Code é único na tabela Course:
            modelBuilder.Entity<Models.AcademicManagement.Course>()
                .HasIndex(c => c.Code)
                .IsUnique();

            // StateInscCourse: cada estado tem unico nome
            modelBuilder.Entity<StateInscCourse>()
                .HasIndex(s => s.Name)
                .IsUnique();

            // CourseState: Name do tipo curso é único
            modelBuilder.Entity<Models.AcademicManagement.CourseState>()
                .HasIndex(cs => cs.Name)
                .IsUnique();
            // StateInscrUc: cada estado de uma inscrição de UC é unico
            modelBuilder.Entity<StateInscrUc>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<InscrCourse>()
                .Property(i => i.FinalAvgGrade)
                .HasPrecision(4, 2);

            modelBuilder.Entity<InscrUC>()
                .Property(i => i.Grade)
                .HasPrecision(4, 2);

            // ApplicationState: name is unique + fixed rows
            modelBuilder.Entity<ApplicationState>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<ApplicationState>().HasData(
                new ApplicationState { ApplicationStateId = ApplicationStateIds.Submitted, Name = "Submitted" },
                new ApplicationState { ApplicationStateId = ApplicationStateIds.WaitingList, Name = "WaitingList" },
                new ApplicationState { ApplicationStateId = ApplicationStateIds.Proposed, Name = "Proposed" },
                new ApplicationState { ApplicationStateId = ApplicationStateIds.Confirmed, Name = "Confirmed" },
                new ApplicationState { ApplicationStateId = ApplicationStateIds.Cancelled, Name = "Cancelled" });

            // AccommodationApplication: a student, academic year or state in use cannot be deleted
            modelBuilder.Entity<AccommodationApplication>()
                .HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AccommodationApplication>()
                .HasOne(e => e.AcademicYear)
                .WithMany()
                .HasForeignKey(e => e.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AccommodationApplication>()
                .HasOne(e => e.ApplicationState)
                .WithMany()
                .HasForeignKey(e => e.ApplicationStateId)
                .OnDelete(DeleteBehavior.Restrict);

            // ResidenceType: name is unique + fixed rows (Female, Male, Mixed)
            modelBuilder.Entity<ResidenceType>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<ResidenceType>().HasData(
                new ResidenceType { ResidenceTypeId = ResidenceTypeIds.Female, Name = "Female", GenderCode = "F" },
                new ResidenceType { ResidenceTypeId = ResidenceTypeIds.Male, Name = "Male", GenderCode = "M" },
                new ResidenceType { ResidenceTypeId = ResidenceTypeIds.Mixed, Name = "Mixed" });

            // ResidenceState: name is unique + fixed rows (Active, Inactive)
            modelBuilder.Entity<ResidenceState>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<ResidenceState>().HasData(
                new ResidenceState { ResidenceStateId = ResidenceStateIds.Active, Name = "Active" },
                new ResidenceState { ResidenceStateId = ResidenceStateIds.Inactive, Name = "Inactive" });

            // Residence: two residences cannot have the same name
            modelBuilder.Entity<Residence>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<Residence>()
                .HasOne(e => e.ResidenceType)
                .WithMany()
                .HasForeignKey(e => e.ResidenceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Residence>()
                .HasOne(e => e.ResidenceState)
                .WithMany()
                .HasForeignKey(e => e.ResidenceStateId)
                .OnDelete(DeleteBehavior.Restrict);

            // ResidenceRoom: the room number is unique inside a residence
            modelBuilder.Entity<ResidenceRoom>()
                .HasIndex(e => new { e.ResidenceId, e.Number })
                .IsUnique();

            modelBuilder.Entity<ResidenceRoom>()
                .HasOne(e => e.Residence)
                .WithMany(r => r.Rooms)
                .HasForeignKey(e => e.ResidenceId)
                .OnDelete(DeleteBehavior.Restrict);

            // AllocationState: name is unique + fixed rows
            modelBuilder.Entity<AllocationState>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<AllocationState>().HasData(
                new AllocationState { AllocationStateId = AllocationStateIds.Proposed, Name = "Proposed" },
                new AllocationState { AllocationStateId = AllocationStateIds.Confirmed, Name = "Confirmed" },
                new AllocationState { AllocationStateId = AllocationStateIds.Active, Name = "Active" },
                new AllocationState { AllocationStateId = AllocationStateIds.Cancelled, Name = "Cancelled" },
                new AllocationState { AllocationStateId = AllocationStateIds.Ended, Name = "Ended" });

            // Allocation: an application has at most one allocation
            modelBuilder.Entity<Allocation>()
                .HasIndex(e => e.AccommodationApplicationId)
                .IsUnique();

            modelBuilder.Entity<Allocation>()
                .HasOne(e => e.AccommodationApplication)
                .WithMany()
                .HasForeignKey(e => e.AccommodationApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Allocation>()
                .HasOne(e => e.ResidenceRoom)
                .WithMany()
                .HasForeignKey(e => e.ResidenceRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Allocation>()
                .HasOne(e => e.ConfirmedBy)
                .WithMany()
                .HasForeignKey(e => e.ConfirmedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Allocation>()
                .HasOne(e => e.AllocationState)
                .WithMany()
                .HasForeignKey(e => e.AllocationStateId)
                .OnDelete(DeleteBehavior.Restrict);

            // ContractState: name is unique + fixed rows
            modelBuilder.Entity<ContractState>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<ContractState>().HasData(
                new ContractState { ContractStateId = ContractStateIds.PendingSignature, Name = "PendingSignature" },
                new ContractState { ContractStateId = ContractStateIds.Active, Name = "Active" },
                new ContractState { ContractStateId = ContractStateIds.Terminated, Name = "Terminated" },
                new ContractState { ContractStateId = ContractStateIds.Cancelled, Name = "Cancelled" });

            // AccommodationSettings: single row (id = 1) with the general settings; 250.00 is a placeholder price
            modelBuilder.Entity<AccommodationSettings>().HasData(
                new AccommodationSettings { AccommodationSettingsId = 1, MonthlyFee = 250.00m });

            // Contract: an allocation has at most one contract
            modelBuilder.Entity<Contract>()
                .HasIndex(e => e.AllocationId)
                .IsUnique();

            modelBuilder.Entity<Contract>()
                .HasOne(e => e.Allocation)
                .WithMany()
                .HasForeignKey(e => e.AllocationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(e => e.SchoolCalendar)
                .WithMany()
                .HasForeignKey(e => e.SchoolCalendarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(e => e.ContractState)
                .WithMany()
                .HasForeignKey(e => e.ContractStateId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentState: name is unique + fixed rows
            modelBuilder.Entity<PaymentState>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<PaymentState>().HasData(
                new PaymentState { PaymentStateId = PaymentStateIds.Pending, Name = "Pending" },
                new PaymentState { PaymentStateId = PaymentStateIds.Paid, Name = "Paid" },
                new PaymentState { PaymentStateId = PaymentStateIds.Overdue, Name = "Overdue" },
                new PaymentState { PaymentStateId = PaymentStateIds.Cancelled, Name = "Cancelled" });

            // MonthlyPayment: one payment per contract and month
            modelBuilder.Entity<MonthlyPayment>()
                .HasIndex(e => new { e.ContractId, e.ReferenceMonth })
                .IsUnique();

            modelBuilder.Entity<MonthlyPayment>()
                .HasOne(e => e.Contract)
                .WithMany()
                .HasForeignKey(e => e.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MonthlyPayment>()
                .HasOne(e => e.PaymentState)
                .WithMany()
                .HasForeignKey(e => e.PaymentStateId)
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
        public DbSet<UnivManagement.Models.AcademicManagement.SchoolCalendar> SchoolCalendar { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.Course> Course { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.InscrUC> InscrUC { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.InscrCourse> InscrCourse { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StudyPlan> StudyPlan { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StudyPlanUC> StudyPlanUC { get; set; } = default!;
        public DbSet<UnivManagement.Models.ServicoFuncionario> ServicoFuncionario { get; set; } = default!;
        public DbSet<UnivManagement.Models.Funcionario> Funcionario { get; set; } = default!;      
        public DbSet<UnivManagement.Models.Convidado> Convidado { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.CourseState> CourseState { get; set; } = default!;     
        public DbSet<UnivManagement.Models.AcademicManagement.StateInscCourse> StateInscCourse { get; set; } = default!;
        public DbSet<UnivManagement.Models.AcademicManagement.StateInscrUc> StateInscrUc { get; set; } = default!;  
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
        public DbSet<UnivManagement.Models.AccommodationManagement.ApplicationState> ApplicationState { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.AccommodationApplication> AccommodationApplication { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.ResidenceType> ResidenceType { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.ResidenceState> ResidenceState { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.Residence> Residence { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.ResidenceRoom> ResidenceRoom { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.AllocationState> AllocationState { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.Allocation> Allocation { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.ContractState> ContractState { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.AccommodationSettings> AccommodationSettings { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.Contract> Contract { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.PaymentState> PaymentState { get; set; } = default!;
        public DbSet<UnivManagement.Models.AccommodationManagement.MonthlyPayment> MonthlyPayment { get; set; } = default!;


    }
}
