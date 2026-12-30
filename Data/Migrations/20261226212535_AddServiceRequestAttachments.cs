using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UnivManagement.Migrations.UniversityDb;

/// <inheritdoc />
public partial class _20261226212535_AddServiceRequestAttachments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AcademicYear",
            columns: table => new
            {
                AcademicYearId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StartYear = table.Column<int>(type: "int", nullable: false),
                EndYear = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AcademicYear", x => x.AcademicYearId);
            });

        migrationBuilder.CreateTable(
            name: "AccommodationPayment",
            columns: table => new
            {
                AccommodationPaymentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccommodationContractId = table.Column<int>(type: "int", nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccommodationPayment", x => x.AccommodationPaymentId);
            });

        migrationBuilder.CreateTable(
            name: "AntigosAlunos",
            columns: table => new
            {
                IdAluno = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Curso = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SituacaoProfissional = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AntigosAlunos", x => x.IdAluno);
            });

        migrationBuilder.CreateTable(
            name: "Autores",
            columns: table => new
            {
                AutorId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Autores", x => x.AutorId);
            });

        migrationBuilder.CreateTable(
            name: "CarteirasDigitais",
            columns: table => new
            {
                CarteiraDigitalId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Saldo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Moeda = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                ClienteId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CarteirasDigitais", x => x.CarteiraDigitalId);
            });

        migrationBuilder.CreateTable(
            name: "ContractStatus",
            columns: table => new
            {
                ContractStatusId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContractStatus", x => x.ContractStatusId);
            });

        migrationBuilder.CreateTable(
            name: "Convidado",
            columns: table => new
            {
                ConvidadoId = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Nif = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Telefone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Convidado", x => x.ConvidadoId);
            });

        migrationBuilder.CreateTable(
            name: "CourseState",
            columns: table => new
            {
                CourseStateId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CourseState", x => x.CourseStateId);
            });

        migrationBuilder.CreateTable(
            name: "Departamentos",
            columns: table => new
            {
                DepartamentoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Departamentos", x => x.DepartamentoId);
            });

        migrationBuilder.CreateTable(
            name: "Docente",
            columns: table => new
            {
                DocenteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Nif = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Telefone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FuncaoDocenteFK = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RegimeFK = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                DataAdmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                Morada = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DepartamentoFk = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Docente", x => x.DocenteId);
            });

        migrationBuilder.CreateTable(
            name: "Empresas",
            columns: table => new
            {
                IdEmpresa = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Setor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Localizacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Contacto = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Empresas", x => x.IdEmpresa);
            });

        migrationBuilder.CreateTable(
            name: "EstadoPossivel",
            columns: table => new
            {
                EstadoPossivelId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NomeEstado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EstadoPossivel", x => x.EstadoPossivelId);
            });

        migrationBuilder.CreateTable(
            name: "FuncaoDocente",
            columns: table => new
            {
                FuncaoDocenteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FuncaoDocente", x => x.FuncaoDocenteId);
            });

        migrationBuilder.CreateTable(
            name: "GestoresEstagio",
            columns: table => new
            {
                IdGestor = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GestoresEstagio", x => x.IdGestor);
            });

        migrationBuilder.CreateTable(
            name: "OrientadoresEstagio",
            columns: table => new
            {
                IdOrientador = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrientadoresEstagio", x => x.IdOrientador);
            });

        migrationBuilder.CreateTable(
            name: "PossibleStatus",
            columns: table => new
            {
                PossibleStatusId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PossibleStatus", x => x.PossibleStatusId);
            });

        migrationBuilder.CreateTable(
            name: "Reserva",
            columns: table => new
            {
                ReservaSalaId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Responsavel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                DataFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SalaFk = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reserva", x => x.ReservaSalaId);
            });

        migrationBuilder.CreateTable(
            name: "Room",
            columns: table => new
            {
                RoomId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResidenceId = table.Column<int>(type: "int", nullable: false),
                Number = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Floor = table.Column<int>(type: "int", nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Room", x => x.RoomId);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestPriorities",
            columns: table => new
            {
                ServiceRequestPriorityId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Level = table.Column<int>(type: "int", nullable: false),
                ResponseDays = table.Column<int>(type: "int", nullable: false),
                Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestPriorities", x => x.ServiceRequestPriorityId);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestStatuses",
            columns: table => new
            {
                ServiceRequestStatusId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                DisplayOrder = table.Column<int>(type: "int", nullable: false),
                IsFinal = table.Column<bool>(type: "bit", nullable: false),
                RequiresNote = table.Column<bool>(type: "bit", nullable: false),
                Color = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestStatuses", x => x.ServiceRequestStatusId);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestTypes",
            columns: table => new
            {
                ServiceRequestTypeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestTypes", x => x.ServiceRequestTypeId);
            });

        migrationBuilder.CreateTable(
            name: "ServicoFuncionario",
            columns: table => new
            {
                ServicoFuncionarioId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServicoFuncionario", x => x.ServicoFuncionarioId);
            });

        migrationBuilder.CreateTable(
            name: "StateInscCourse",
            columns: table => new
            {
                StateInscCourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StateInscCourse", x => x.StateInscCourseId);
            });

        migrationBuilder.CreateTable(
            name: "StateInscrUc",
            columns: table => new
            {
                StateInscrUcId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StateInscrUc", x => x.StateInscrUcId);
            });

        migrationBuilder.CreateTable(
            name: "StayRecord",
            columns: table => new
            {
                StayRecordId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoomAllocationId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ConditionNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                RecordedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StayRecord", x => x.StayRecordId);
            });

        migrationBuilder.CreateTable(
            name: "Student",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NumStudent = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Gender = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                Address = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                NIF = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                Email = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                CountryPhoneCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Telephone = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Student", x => x.StudentId);
            });

        migrationBuilder.CreateTable(
            name: "StudyPlan",
            columns: table => new
            {
                StudyPlanId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EctsTotal = table.Column<int>(type: "int", nullable: false),
                EctsTotalYear = table.Column<int>(type: "int", nullable: false),
                MinEctsYear2 = table.Column<int>(type: "int", nullable: false),
                MinEctsYear3 = table.Column<int>(type: "int", nullable: false),
                NumYears = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateOnly>(type: "date", nullable: false),
                UseStartDate = table.Column<int>(type: "int", nullable: true),
                UseEndDate = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StudyPlan", x => x.StudyPlanId);
            });

        migrationBuilder.CreateTable(
            name: "StudyPlanUC",
            columns: table => new
            {
                StudyPlanUCId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudyPlanId = table.Column<int>(type: "int", nullable: false),
                UcId = table.Column<int>(type: "int", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                Semester = table.Column<int>(type: "int", nullable: false),
                ValueEcts = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StudyPlanUC", x => x.StudyPlanUCId);
            });

        migrationBuilder.CreateTable(
            name: "Tipos",
            columns: table => new
            {
                TipoObraId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NomeTipo = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tipos", x => x.TipoObraId);
            });

        migrationBuilder.CreateTable(
            name: "TiposRefeicao",
            columns: table => new
            {
                TipoRefeicaoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TiposRefeicao", x => x.TipoRefeicaoId);
            });

        migrationBuilder.CreateTable(
            name: "UC",
            columns: table => new
            {
                UcId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Acronym = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UC", x => x.UcId);
            });

        migrationBuilder.CreateTable(
            name: "SchoolCalendar",
            columns: table => new
            {
                SchoolCalendarId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StartYear = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndYear = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartSemesterS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndSemesterS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartFreqExamS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndFreqExamS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartResitExamS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndResitExamS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartSpecialExamS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndSpecialExamS1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartSemesterS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndSemesterS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartFreqExamS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndFreqExamS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartResitExamS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndResitExamS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartSpecialExamS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndSpecialExamS2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                AcademicYearId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SchoolCalendar", x => x.SchoolCalendarId);
                table.ForeignKey(
                    name: "FK_SchoolCalendar_AcademicYear_AcademicYearId",
                    column: x => x.AcademicYearId,
                    principalTable: "AcademicYear",
                    principalColumn: "AcademicYearId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Carreiras",
            columns: table => new
            {
                IdCarreira = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CargoAtual = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EmpresaAtual = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Competencias = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Certificacoes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                HistoricoProfissional = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdAluno = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Carreiras", x => x.IdCarreira);
                table.ForeignKey(
                    name: "FK_Carreiras_AntigosAlunos_IdAluno",
                    column: x => x.IdAluno,
                    principalTable: "AntigosAlunos",
                    principalColumn: "IdAluno",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccommodationContract",
            columns: table => new
            {
                AccommodationContractId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoomAllocationId = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                MonthlyRent = table.Column<decimal>(type: "decimal(18,2)", precision: 10, scale: 2, nullable: false),
                Deposit = table.Column<decimal>(type: "decimal(18,2)", precision: 10, scale: 2, nullable: false),
                ContractStatusId = table.Column<int>(type: "int", nullable: false),
                SignedDocumentId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccommodationContract", x => x.AccommodationContractId);
                table.ForeignKey(
                    name: "FK_AccommodationContract_ContractStatus_ContractStatusId",
                    column: x => x.ContractStatusId,
                    principalTable: "ContractStatus",
                    principalColumn: "ContractStatusId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "HorarioAtendimento",
            columns: table => new
            {
                AtendimentoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Semestre = table.Column<int>(type: "int", nullable: false),
                DiaSemana = table.Column<int>(type: "int", nullable: false),
                HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                HoraFim = table.Column<TimeOnly>(type: "time", nullable: false),
                Modalidade = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                RequerMarcacao = table.Column<bool>(type: "bit", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Observacoes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                DocenteId = table.Column<int>(type: "int", nullable: false),
                DepartamentoId = table.Column<int>(type: "int", nullable: false),
                AcademicYearId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HorarioAtendimento", x => x.AtendimentoId);
                table.ForeignKey(
                    name: "FK_HorarioAtendimento_AcademicYear_AcademicYearId",
                    column: x => x.AcademicYearId,
                    principalTable: "AcademicYear",
                    principalColumn: "AcademicYearId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HorarioAtendimento_Departamentos_DepartamentoId",
                    column: x => x.DepartamentoId,
                    principalTable: "Departamentos",
                    principalColumn: "DepartamentoId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HorarioAtendimento_Docente_DocenteId",
                    column: x => x.DocenteId,
                    principalTable: "Docente",
                    principalColumn: "DocenteId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Empregadores",
            columns: table => new
            {
                IdEmpregador = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdEmpresa = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Empregadores", x => x.IdEmpregador);
                table.ForeignKey(
                    name: "FK_Empregadores_Empresas_IdEmpresa",
                    column: x => x.IdEmpresa,
                    principalTable: "Empresas",
                    principalColumn: "IdEmpresa",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ofertas",
            columns: table => new
            {
                IdOferta = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Localizacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Requisitos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Remuneracao = table.Column<double>(type: "float", nullable: false),
                DataLimite = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdEmpresa = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ofertas", x => x.IdOferta);
                table.ForeignKey(
                    name: "FK_Ofertas_Empresas_IdEmpresa",
                    column: x => x.IdEmpresa,
                    principalTable: "Empresas",
                    principalColumn: "IdEmpresa",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestCatalogItems",
            columns: table => new
            {
                ServiceRequestCatalogItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ServiceRequestTypeId = table.Column<int>(type: "int", nullable: false),
                ProcessingDays = table.Column<int>(type: "int", nullable: false),
                RequiredDocuments = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestCatalogItems", x => x.ServiceRequestCatalogItemId);
                table.ForeignKey(
                    name: "FK_ServiceRequestCatalogItems_ServiceRequestTypes_ServiceRequestTypeId",
                    column: x => x.ServiceRequestTypeId,
                    principalTable: "ServiceRequestTypes",
                    principalColumn: "ServiceRequestTypeId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequests",
            columns: table => new
            {
                ServiceRequestId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ServiceRequestTypeId = table.Column<int>(type: "int", nullable: false),
                ServiceRequestStatusId = table.Column<int>(type: "int", nullable: false),
                RequesterName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                RequesterEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                AssignedTo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequests", x => x.ServiceRequestId);
                table.ForeignKey(
                    name: "FK_ServiceRequests_ServiceRequestStatuses_ServiceRequestStatusId",
                    column: x => x.ServiceRequestStatusId,
                    principalTable: "ServiceRequestStatuses",
                    principalColumn: "ServiceRequestStatusId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceRequests_ServiceRequestTypes_ServiceRequestTypeId",
                    column: x => x.ServiceRequestTypeId,
                    principalTable: "ServiceRequestTypes",
                    principalColumn: "ServiceRequestTypeId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Funcionario",
            columns: table => new
            {
                FuncionarioId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Nif = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Telefone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                DataAdmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                Morada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ServicoFuncionarioId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Funcionario", x => x.FuncionarioId);
                table.ForeignKey(
                    name: "FK_Funcionario_ServicoFuncionario_ServicoFuncionarioId",
                    column: x => x.ServicoFuncionarioId,
                    principalTable: "ServicoFuncionario",
                    principalColumn: "ServicoFuncionarioId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccommodationApplication",
            columns: table => new
            {
                AccommodationApplicationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                AcademicYearId = table.Column<int>(type: "int", nullable: false),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                HasScholarshipPriority = table.Column<bool>(type: "bit", nullable: false),
                PriorityCheckedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                PriorityOverrideReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccommodationApplication", x => x.AccommodationApplicationId);
                table.ForeignKey(
                    name: "FK_AccommodationApplication_AcademicYear_AcademicYearId",
                    column: x => x.AcademicYearId,
                    principalTable: "AcademicYear",
                    principalColumn: "AcademicYearId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AccommodationApplication_Student_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Student",
                    principalColumn: "StudentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InscrCourse",
            columns: table => new
            {
                InscrCourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DateInscr = table.Column<DateOnly>(type: "date", nullable: false),
                DateGrad = table.Column<DateOnly>(type: "date", nullable: true),
                FinalAvgGrade = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                CourseFeePaid = table.Column<bool>(type: "bit", nullable: false),
                CourseStudyPlanYearId = table.Column<int>(type: "int", nullable: false),
                StudentId = table.Column<int>(type: "int", nullable: false),
                AcademicYearId = table.Column<int>(type: "int", nullable: false),
                StateInscCourseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InscrCourse", x => x.InscrCourseId);
                table.ForeignKey(
                    name: "FK_InscrCourse_AcademicYear_AcademicYearId",
                    column: x => x.AcademicYearId,
                    principalTable: "AcademicYear",
                    principalColumn: "AcademicYearId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InscrCourse_StateInscCourse_StateInscCourseId",
                    column: x => x.StateInscCourseId,
                    principalTable: "StateInscCourse",
                    principalColumn: "StateInscCourseId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InscrCourse_Student_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Student",
                    principalColumn: "StudentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Obras",
            columns: table => new
            {
                ObraId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ISBN_ISSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                TipoObraId = table.Column<int>(type: "int", nullable: false),
                ValorMulta = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Obras", x => x.ObraId);
                table.ForeignKey(
                    name: "FK_Obras_Tipos_TipoObraId",
                    column: x => x.TipoObraId,
                    principalTable: "Tipos",
                    principalColumn: "TipoObraId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Refeicoes",
            columns: table => new
            {
                RefeicaoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Preco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TipoRefeicaoId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Refeicoes", x => x.RefeicaoId);
                table.ForeignKey(
                    name: "FK_Refeicoes_TiposRefeicao_TipoRefeicaoId",
                    column: x => x.TipoRefeicaoId,
                    principalTable: "TiposRefeicao",
                    principalColumn: "TipoRefeicaoId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AtribuicaoDocente",
            columns: table => new
            {
                AtribuicaoDocenteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DocenteId = table.Column<int>(type: "int", nullable: false),
                UcId = table.Column<int>(type: "int", nullable: false),
                AcademicYearId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AtribuicaoDocente", x => x.AtribuicaoDocenteId);
                table.ForeignKey(
                    name: "FK_AtribuicaoDocente_AcademicYear_AcademicYearId",
                    column: x => x.AcademicYearId,
                    principalTable: "AcademicYear",
                    principalColumn: "AcademicYearId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AtribuicaoDocente_Docente_DocenteId",
                    column: x => x.DocenteId,
                    principalTable: "Docente",
                    principalColumn: "DocenteId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AtribuicaoDocente_UC_UcId",
                    column: x => x.UcId,
                    principalTable: "UC",
                    principalColumn: "UcId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Course",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                AcademicDegree = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Acronym = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CourseState = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                SchoolCalendarId = table.Column<int>(type: "int", nullable: false),
                DocenteId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Course", x => x.CourseId);
                table.ForeignKey(
                    name: "FK_Course_Docente_DocenteId",
                    column: x => x.DocenteId,
                    principalTable: "Docente",
                    principalColumn: "DocenteId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Course_SchoolCalendar_SchoolCalendarId",
                    column: x => x.SchoolCalendarId,
                    principalTable: "SchoolCalendar",
                    principalColumn: "SchoolCalendarId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Estagios",
            columns: table => new
            {
                IdEstagio = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                DataFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                Duracao = table.Column<int>(type: "int", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PlanoTrabalhos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdAluno = table.Column<int>(type: "int", nullable: false),
                IdEmpregador = table.Column<int>(type: "int", nullable: false),
                IdGestor = table.Column<int>(type: "int", nullable: false),
                IdOrientador = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Estagios", x => x.IdEstagio);
                table.ForeignKey(
                    name: "FK_Estagios_AntigosAlunos_IdAluno",
                    column: x => x.IdAluno,
                    principalTable: "AntigosAlunos",
                    principalColumn: "IdAluno",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Estagios_Empregadores_IdEmpregador",
                    column: x => x.IdEmpregador,
                    principalTable: "Empregadores",
                    principalColumn: "IdEmpregador",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Estagios_GestoresEstagio_IdGestor",
                    column: x => x.IdGestor,
                    principalTable: "GestoresEstagio",
                    principalColumn: "IdGestor",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Estagios_OrientadoresEstagio_IdOrientador",
                    column: x => x.IdOrientador,
                    principalTable: "OrientadoresEstagio",
                    principalColumn: "IdOrientador");
            });

        migrationBuilder.CreateTable(
            name: "Candidaturas",
            columns: table => new
            {
                IdCandidatura = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DataCandidatura = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Curriculo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdAluno = table.Column<int>(type: "int", nullable: false),
                IdOferta = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Candidaturas", x => x.IdCandidatura);
                table.ForeignKey(
                    name: "FK_Candidaturas_AntigosAlunos_IdAluno",
                    column: x => x.IdAluno,
                    principalTable: "AntigosAlunos",
                    principalColumn: "IdAluno",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Candidaturas_Ofertas_IdOferta",
                    column: x => x.IdOferta,
                    principalTable: "Ofertas",
                    principalColumn: "IdOferta",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestAssignments",
            columns: table => new
            {
                ServiceRequestAssignmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ServiceRequestId = table.Column<int>(type: "int", nullable: false),
                FuncionarioId = table.Column<int>(type: "int", nullable: true),
                DepartamentoId = table.Column<int>(type: "int", nullable: true),
                AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestAssignments", x => x.ServiceRequestAssignmentId);
                table.ForeignKey(
                    name: "FK_ServiceRequestAssignments_ServiceRequests_ServiceRequestId",
                    column: x => x.ServiceRequestId,
                    principalTable: "ServiceRequests",
                    principalColumn: "ServiceRequestId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestAttachments",
            columns: table => new
            {
                ServiceRequestAttachmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ServiceRequestId = table.Column<int>(type: "int", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                SizeInKb = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestAttachments", x => x.ServiceRequestAttachmentId);
                table.ForeignKey(
                    name: "FK_ServiceRequestAttachments_ServiceRequests_ServiceRequestId",
                    column: x => x.ServiceRequestId,
                    principalTable: "ServiceRequests",
                    principalColumn: "ServiceRequestId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestComments",
            columns: table => new
            {
                ServiceRequestCommentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ServiceRequestId = table.Column<int>(type: "int", nullable: false),
                Author = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestComments", x => x.ServiceRequestCommentId);
                table.ForeignKey(
                    name: "FK_ServiceRequestComments_ServiceRequests_ServiceRequestId",
                    column: x => x.ServiceRequestId,
                    principalTable: "ServiceRequests",
                    principalColumn: "ServiceRequestId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequestHistories",
            columns: table => new
            {
                ServiceRequestHistoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ServiceRequestId = table.Column<int>(type: "int", nullable: false),
                OldStatusId = table.Column<int>(type: "int", nullable: true),
                NewStatusId = table.Column<int>(type: "int", nullable: true),
                Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequestHistories", x => x.ServiceRequestHistoryId);
                table.ForeignKey(
                    name: "FK_ServiceRequestHistories_ServiceRequestStatuses_NewStatusId",
                    column: x => x.NewStatusId,
                    principalTable: "ServiceRequestStatuses",
                    principalColumn: "ServiceRequestStatusId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceRequestHistories_ServiceRequestStatuses_OldStatusId",
                    column: x => x.OldStatusId,
                    principalTable: "ServiceRequestStatuses",
                    principalColumn: "ServiceRequestStatusId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceRequestHistories_ServiceRequests_ServiceRequestId",
                    column: x => x.ServiceRequestId,
                    principalTable: "ServiceRequests",
                    principalColumn: "ServiceRequestId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ApplicationStatusHistory",
            columns: table => new
            {
                ApplicationStatusHistoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccommodationApplicationId = table.Column<int>(type: "int", nullable: false),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ChangedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApplicationStatusHistory", x => x.ApplicationStatusHistoryId);
                table.ForeignKey(
                    name: "FK_ApplicationStatusHistory_AccommodationApplication_AccommodationApplicationId",
                    column: x => x.AccommodationApplicationId,
                    principalTable: "AccommodationApplication",
                    principalColumn: "AccommodationApplicationId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InscrUC",
            columns: table => new
            {
                InscrUCId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DateInscr = table.Column<DateOnly>(type: "date", nullable: false),
                DateEnd = table.Column<DateOnly>(type: "date", nullable: true),
                Grade = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                UcId = table.Column<int>(type: "int", nullable: false),
                InscrCourseId = table.Column<int>(type: "int", nullable: false),
                StateInscrUcId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InscrUC", x => x.InscrUCId);
                table.ForeignKey(
                    name: "FK_InscrUC_InscrCourse_InscrCourseId",
                    column: x => x.InscrCourseId,
                    principalTable: "InscrCourse",
                    principalColumn: "InscrCourseId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InscrUC_StateInscrUc_StateInscrUcId",
                    column: x => x.StateInscrUcId,
                    principalTable: "StateInscrUc",
                    principalColumn: "StateInscrUcId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InscrUC_UC_UcId",
                    column: x => x.UcId,
                    principalTable: "UC",
                    principalColumn: "UcId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Exemplares",
            columns: table => new
            {
                ExemplarId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Codigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ObraId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Exemplares", x => x.ExemplarId);
                table.ForeignKey(
                    name: "FK_Exemplares_Obras_ObraId",
                    column: x => x.ObraId,
                    principalTable: "Obras",
                    principalColumn: "ObraId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObrasAutores",
            columns: table => new
            {
                ObraAutorId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ObraId = table.Column<int>(type: "int", nullable: false),
                AutorId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObrasAutores", x => x.ObraAutorId);
                table.ForeignKey(
                    name: "FK_ObrasAutores_Autores_AutorId",
                    column: x => x.AutorId,
                    principalTable: "Autores",
                    principalColumn: "AutorId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ObrasAutores_Obras_ObraId",
                    column: x => x.ObraId,
                    principalTable: "Obras",
                    principalColumn: "ObraId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Avaliacoes",
            columns: table => new
            {
                IdAvaliacao = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DataAvaliacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                Classificacao = table.Column<double>(type: "float", nullable: false),
                Observacoes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdEstagio = table.Column<int>(type: "int", nullable: false),
                IdOrientador = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Avaliacoes", x => x.IdAvaliacao);
                table.ForeignKey(
                    name: "FK_Avaliacoes_Estagios_IdEstagio",
                    column: x => x.IdEstagio,
                    principalTable: "Estagios",
                    principalColumn: "IdEstagio",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Avaliacoes_OrientadoresEstagio_IdOrientador",
                    column: x => x.IdOrientador,
                    principalTable: "OrientadoresEstagio",
                    principalColumn: "IdOrientador",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RelatoriosEstagio",
            columns: table => new
            {
                IdRelatorio = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DataEntrega = table.Column<DateTime>(type: "datetime2", nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Ficheiro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdEstagio = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RelatoriosEstagio", x => x.IdRelatorio);
                table.ForeignKey(
                    name: "FK_RelatoriosEstagio_Estagios_IdEstagio",
                    column: x => x.IdEstagio,
                    principalTable: "Estagios",
                    principalColumn: "IdEstagio",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "ContractStatus",
            columns: new[] { "ContractStatusId", "Name" },
            values: new object[,]
            {
                { 1, "Pendente" },
                { 2, "Ativo" },
                { 3, "Terminado" },
                { 4, "Expirado" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_AccommodationApplication_AcademicYearId",
            table: "AccommodationApplication",
            column: "AcademicYearId");

        migrationBuilder.CreateIndex(
            name: "IX_AccommodationApplication_StudentId",
            table: "AccommodationApplication",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_AccommodationContract_ContractStatusId",
            table: "AccommodationContract",
            column: "ContractStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationStatusHistory_AccommodationApplicationId",
            table: "ApplicationStatusHistory",
            column: "AccommodationApplicationId");

        migrationBuilder.CreateIndex(
            name: "IX_AtribuicaoDocente_AcademicYearId",
            table: "AtribuicaoDocente",
            column: "AcademicYearId");

        migrationBuilder.CreateIndex(
            name: "IX_AtribuicaoDocente_DocenteId_UcId_AcademicYearId",
            table: "AtribuicaoDocente",
            columns: new[] { "DocenteId", "UcId", "AcademicYearId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AtribuicaoDocente_UcId",
            table: "AtribuicaoDocente",
            column: "UcId");

        migrationBuilder.CreateIndex(
            name: "IX_Avaliacoes_IdEstagio",
            table: "Avaliacoes",
            column: "IdEstagio");

        migrationBuilder.CreateIndex(
            name: "IX_Avaliacoes_IdOrientador",
            table: "Avaliacoes",
            column: "IdOrientador");

        migrationBuilder.CreateIndex(
            name: "IX_Candidaturas_IdAluno",
            table: "Candidaturas",
            column: "IdAluno");

        migrationBuilder.CreateIndex(
            name: "IX_Candidaturas_IdOferta",
            table: "Candidaturas",
            column: "IdOferta");

        migrationBuilder.CreateIndex(
            name: "IX_Carreiras_IdAluno",
            table: "Carreiras",
            column: "IdAluno",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ContractStatus_Name",
            table: "ContractStatus",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Course_Code",
            table: "Course",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Course_DocenteId",
            table: "Course",
            column: "DocenteId");

        migrationBuilder.CreateIndex(
            name: "IX_Course_SchoolCalendarId",
            table: "Course",
            column: "SchoolCalendarId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseState_Name",
            table: "CourseState",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Empregadores_IdEmpresa",
            table: "Empregadores",
            column: "IdEmpresa");

        migrationBuilder.CreateIndex(
            name: "IX_Estagios_IdAluno",
            table: "Estagios",
            column: "IdAluno");

        migrationBuilder.CreateIndex(
            name: "IX_Estagios_IdEmpregador",
            table: "Estagios",
            column: "IdEmpregador");

        migrationBuilder.CreateIndex(
            name: "IX_Estagios_IdGestor",
            table: "Estagios",
            column: "IdGestor");

        migrationBuilder.CreateIndex(
            name: "IX_Estagios_IdOrientador",
            table: "Estagios",
            column: "IdOrientador");

        migrationBuilder.CreateIndex(
            name: "IX_Exemplares_ObraId",
            table: "Exemplares",
            column: "ObraId");

        migrationBuilder.CreateIndex(
            name: "IX_Funcionario_ServicoFuncionarioId",
            table: "Funcionario",
            column: "ServicoFuncionarioId");

        migrationBuilder.CreateIndex(
            name: "IX_HorarioAtendimento_AcademicYearId",
            table: "HorarioAtendimento",
            column: "AcademicYearId");

        migrationBuilder.CreateIndex(
            name: "IX_HorarioAtendimento_DepartamentoId",
            table: "HorarioAtendimento",
            column: "DepartamentoId");

        migrationBuilder.CreateIndex(
            name: "IX_HorarioAtendimento_DocenteId",
            table: "HorarioAtendimento",
            column: "DocenteId");

        migrationBuilder.CreateIndex(
            name: "IX_InscrCourse_AcademicYearId",
            table: "InscrCourse",
            column: "AcademicYearId");

        migrationBuilder.CreateIndex(
            name: "IX_InscrCourse_StateInscCourseId",
            table: "InscrCourse",
            column: "StateInscCourseId");

        migrationBuilder.CreateIndex(
            name: "IX_InscrCourse_StudentId",
            table: "InscrCourse",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_InscrUC_InscrCourseId",
            table: "InscrUC",
            column: "InscrCourseId");

        migrationBuilder.CreateIndex(
            name: "IX_InscrUC_StateInscrUcId",
            table: "InscrUC",
            column: "StateInscrUcId");

        migrationBuilder.CreateIndex(
            name: "IX_InscrUC_UcId",
            table: "InscrUC",
            column: "UcId");

        migrationBuilder.CreateIndex(
            name: "IX_Obras_TipoObraId",
            table: "Obras",
            column: "TipoObraId");

        migrationBuilder.CreateIndex(
            name: "IX_ObrasAutores_AutorId",
            table: "ObrasAutores",
            column: "AutorId");

        migrationBuilder.CreateIndex(
            name: "IX_ObrasAutores_ObraId_AutorId",
            table: "ObrasAutores",
            columns: new[] { "ObraId", "AutorId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ofertas_IdEmpresa",
            table: "Ofertas",
            column: "IdEmpresa");

        migrationBuilder.CreateIndex(
            name: "IX_Refeicoes_TipoRefeicaoId",
            table: "Refeicoes",
            column: "TipoRefeicaoId");

        migrationBuilder.CreateIndex(
            name: "IX_RelatoriosEstagio_IdEstagio",
            table: "RelatoriosEstagio",
            column: "IdEstagio");

        migrationBuilder.CreateIndex(
            name: "IX_Room_ResidenceId_Number",
            table: "Room",
            columns: new[] { "ResidenceId", "Number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SchoolCalendar_AcademicYearId",
            table: "SchoolCalendar",
            column: "AcademicYearId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestAssignments_ServiceRequestId",
            table: "ServiceRequestAssignments",
            column: "ServiceRequestId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestAttachments_ServiceRequestId_FileName",
            table: "ServiceRequestAttachments",
            columns: new[] { "ServiceRequestId", "FileName" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestCatalogItems_Name",
            table: "ServiceRequestCatalogItems",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestCatalogItems_ServiceRequestTypeId",
            table: "ServiceRequestCatalogItems",
            column: "ServiceRequestTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestComments_ServiceRequestId",
            table: "ServiceRequestComments",
            column: "ServiceRequestId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestHistories_NewStatusId",
            table: "ServiceRequestHistories",
            column: "NewStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestHistories_OldStatusId",
            table: "ServiceRequestHistories",
            column: "OldStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestHistories_ServiceRequestId",
            table: "ServiceRequestHistories",
            column: "ServiceRequestId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestPriorities_Level",
            table: "ServiceRequestPriorities",
            column: "Level",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestPriorities_Name",
            table: "ServiceRequestPriorities",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_ServiceRequestStatusId",
            table: "ServiceRequests",
            column: "ServiceRequestStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_ServiceRequestTypeId",
            table: "ServiceRequests",
            column: "ServiceRequestTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestStatuses_Name",
            table: "ServiceRequestStatuses",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequestTypes_Name",
            table: "ServiceRequestTypes",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StateInscCourse_Name",
            table: "StateInscCourse",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StateInscrUc_Name",
            table: "StateInscrUc",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Student_Email",
            table: "Student",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Student_NIF",
            table: "Student",
            column: "NIF",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Student_NumStudent",
            table: "Student",
            column: "NumStudent",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Student_Telephone",
            table: "Student",
            column: "Telephone",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UC_Code",
            table: "UC",
            column: "Code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccommodationContract");

        migrationBuilder.DropTable(
            name: "AccommodationPayment");

        migrationBuilder.DropTable(
            name: "ApplicationStatusHistory");

        migrationBuilder.DropTable(
            name: "AtribuicaoDocente");

        migrationBuilder.DropTable(
            name: "Avaliacoes");

        migrationBuilder.DropTable(
            name: "Candidaturas");

        migrationBuilder.DropTable(
            name: "Carreiras");

        migrationBuilder.DropTable(
            name: "CarteirasDigitais");

        migrationBuilder.DropTable(
            name: "Convidado");

        migrationBuilder.DropTable(
            name: "Course");

        migrationBuilder.DropTable(
            name: "CourseState");

        migrationBuilder.DropTable(
            name: "EstadoPossivel");

        migrationBuilder.DropTable(
            name: "Exemplares");

        migrationBuilder.DropTable(
            name: "FuncaoDocente");

        migrationBuilder.DropTable(
            name: "Funcionario");

        migrationBuilder.DropTable(
            name: "HorarioAtendimento");

        migrationBuilder.DropTable(
            name: "InscrUC");

        migrationBuilder.DropTable(
            name: "ObrasAutores");

        migrationBuilder.DropTable(
            name: "PossibleStatus");

        migrationBuilder.DropTable(
            name: "Refeicoes");

        migrationBuilder.DropTable(
            name: "RelatoriosEstagio");

        migrationBuilder.DropTable(
            name: "Reserva");

        migrationBuilder.DropTable(
            name: "Room");

        migrationBuilder.DropTable(
            name: "ServiceRequestAssignments");

        migrationBuilder.DropTable(
            name: "ServiceRequestAttachments");

        migrationBuilder.DropTable(
            name: "ServiceRequestCatalogItems");

        migrationBuilder.DropTable(
            name: "ServiceRequestComments");

        migrationBuilder.DropTable(
            name: "ServiceRequestHistories");

        migrationBuilder.DropTable(
            name: "ServiceRequestPriorities");

        migrationBuilder.DropTable(
            name: "StayRecord");

        migrationBuilder.DropTable(
            name: "StudyPlan");

        migrationBuilder.DropTable(
            name: "StudyPlanUC");

        migrationBuilder.DropTable(
            name: "ContractStatus");

        migrationBuilder.DropTable(
            name: "AccommodationApplication");

        migrationBuilder.DropTable(
            name: "Ofertas");

        migrationBuilder.DropTable(
            name: "SchoolCalendar");

        migrationBuilder.DropTable(
            name: "ServicoFuncionario");

        migrationBuilder.DropTable(
            name: "Departamentos");

        migrationBuilder.DropTable(
            name: "Docente");

        migrationBuilder.DropTable(
            name: "InscrCourse");

        migrationBuilder.DropTable(
            name: "StateInscrUc");

        migrationBuilder.DropTable(
            name: "UC");

        migrationBuilder.DropTable(
            name: "Autores");

        migrationBuilder.DropTable(
            name: "Obras");

        migrationBuilder.DropTable(
            name: "TiposRefeicao");

        migrationBuilder.DropTable(
            name: "Estagios");

        migrationBuilder.DropTable(
            name: "ServiceRequests");

        migrationBuilder.DropTable(
            name: "AcademicYear");

        migrationBuilder.DropTable(
            name: "StateInscCourse");

        migrationBuilder.DropTable(
            name: "Student");

        migrationBuilder.DropTable(
            name: "Tipos");

        migrationBuilder.DropTable(
            name: "AntigosAlunos");

        migrationBuilder.DropTable(
            name: "Empregadores");

        migrationBuilder.DropTable(
            name: "GestoresEstagio");

        migrationBuilder.DropTable(
            name: "OrientadoresEstagio");

        migrationBuilder.DropTable(
            name: "ServiceRequestStatuses");

        migrationBuilder.DropTable(
            name: "ServiceRequestTypes");

        migrationBuilder.DropTable(
            name: "Empresas");
    }
}
