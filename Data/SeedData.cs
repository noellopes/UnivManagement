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
        internal static void Populate(UniversityDbContext? db)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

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

            var deptInformatica = db.Departamentos.FirstOrDefault(d => d.Nome == " Departamento de Informática");
            var deptMatematica = db.Departamentos.FirstOrDefault(d => d.Nome == "Departamento de Matemática");
            var deptGestao = db.Departamentos.FirstOrDefault(d => d.Nome == "Departamento de Gestão");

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
        private static void PopulateDocentes(UniversityDbContext db)
        {
            if (db.Docentes.Any()) return;

            var deptInformatica = db.Departamentos.FirstOrDefault(d => d.Nome == "Informática");
            var deptMatematica = db.Departamentos.FirstOrDefault(d => d.Nome == "Matemática");
            var deptGestao = db.Departamentos.FirstOrDefault(d => d.Nome == "Gestão");

            var docentes = new List<Docente>
            {
                new Docente
                {
                    NumDocente = 101,
                    Nome = "Ana Martins",
                    Nif = "234567891",
                    Email = "ana.martins@upg.pt",
                    Telefone = "912345671",
                    Ativo = true,
                    DataAdmissao = new DateTime(2021, 9, 15),
                    Morada = "Rua da Universidade, 10",
                    DepartamentoId = deptInformatica?.DepartamentoId
                },
                new Docente
                {
                    NumDocente = 102,
                    Nome = "Carlos Ferreira",
                    Nif = "234567892",
                    Email = "carlos.ferreira@upg.pt",
                    Telefone = "912345672",
                    Ativo = true,
                    DataAdmissao = new DateTime(2022, 2, 1),
                    Morada = "Avenida Central, 45",
                    DepartamentoId = deptMatematica?.DepartamentoId
                },
                new Docente
                {
                    NumDocente = 103,
                    Nome = "Sofia Almeida",
                    Nif = "234567893",
                    Email = "sofia.almeida@upg.pt",
                    Telefone = "912345673",
                    Ativo = true,
                    DataAdmissao = new DateTime(2023, 10, 1),
                    Morada = "Praça do Município, 8",
                    DepartamentoId = deptGestao?.DepartamentoId
                }
            };

            db.EstadoReservas.AddRange(estados);
            db.SaveChanges();
            db.Docentes.AddRange(docentes);
            db.SaveChanges();
        }


    }
}
    