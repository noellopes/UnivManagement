using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnivManagement.Data;

namespace UnivManagement.Models.AcademicManagement;

/// <summary>
/// Curricular unit model class from Academic Management domain.
/// A UC is an independent entity associated with a StudyPlan.
/// </summary>
public class UC {
    public int UcId { get; set; }

    [Required(ErrorMessage = "O {0} da UC é obrigatório.")]
    [StringLength(6, MinimumLength = 1, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9]{1,6}$", ErrorMessage = "O {0} deve conter entre 1 e 6 caracteres alfanuméricos.")]
    [Display(Name = "Código")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(100, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Nome da UC")]
    public string Name { get; set; } = string.Empty;

    [StringLength(10, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Sigla")]
    public string? Acronym { get; set; }

    [StringLength(500, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Descrição")]
    public string? Description { get; set; }

    [Range(0, 500, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Valor ECTS")]
    public int ValueECTS { get; set; }

    [Range(0, 1000, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Número de Horas")]
    public int NumHours { get; set; }

    [Range(1, 10, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Semestre")]
    public int Semester { get; set; }

    [Range(1, 5, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Ano")]
    public int Year { get; set; }

    [Display(Name = "Plano de Estudos ID")]
    public int? StudyPlanId { get; set; } // Optional.

    public StudyPlan? StudyPlan { get; set; }
}

public class UCConfiguration : IEntityTypeConfiguration<UC> {
    public void Configure(EntityTypeBuilder<UC> builder) {
        builder.HasIndex(u => u.Code).IsUnique();

        // UC is independent: deleting a StudyPlan detaches its UCs.
        builder.HasOne(u => u.StudyPlan)
            .WithMany()
            .HasForeignKey(u => u.StudyPlanId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public static class UCSeeder {
    public static void Seed(UniversityDbContext db) {
        if (db.UC.Any()) return;

        db.UC.AddRange(
            new UC {
                Code = "PROG01",
                Name = "Programação I",
                Acronym = "PROG1",
                Description = "Introdução aos fundamentos da programação imperativa.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "PROG02",
                Name = "Programação II",
                Acronym = "PROG2",
                Description = "Programação orientada a objetos e estruturas de dados.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "MAT01",
                Name = "Análise Matemática",
                Acronym = "AMAT",
                Description = "Cálculo diferencial e integral.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "MAT02",
                Name = "Álgebra Linear",
                Acronym = "ALIN",
                Description = "Matrizes, sistemas lineares e espaços vetoriais.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "BD01",
                Name = "Bases de Dados",
                Acronym = "BD",
                Description = "Modelação relacional, SQL e normalização.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "SO01",
                Name = "Sistemas Operativos",
                Acronym = "SO",
                Description = "Processos, threads, gestão de memória e sistemas de ficheiros.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "RC01",
                Name = "Redes de Computadores",
                Acronym = "RC",
                Description = "Modelo OSI/TCP-IP, routing e switching.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "EST01",
                Name = "Estatística",
                Acronym = "EST",
                Description = "Probabilidade, inferência estatística e amostragem.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "ES01",
                Name = "Engenharia de Software",
                Acronym = "ES",
                Description = "Ciclo de vida, requisitos, arquitetura e testes.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "IA01",
                Name = "Inteligência Artificial",
                Acronym = "IA",
                Description = "Pesquisa, representação do conhecimento e machine learning introdutório.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "SEG01",
                Name = "Segurança Informática",
                Acronym = "SEG",
                Description = "Criptografia, autenticação e segurança de aplicações.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            },
            new UC {
                Code = "PDM01",
                Name = "Programação para Dispositivos Móveis",
                Acronym = "PDM",
                Description = "Desenvolvimento de aplicações móveis.",
                ValueECTS = 6,
                NumHours = 60,
                Semester = 1,
                Year = 1
            }
        );

        db.SaveChanges();
    }
}
