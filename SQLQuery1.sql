INSERT INTO dbo.Docente
    (Nome, Nif, Email, Telefone, FuncaoDocenteFK, RegimeFK, Ativo, DataAdmissao, Morada, DepartamentoFk)
SELECT v.Nome, v.Nif, v.Email, v.Telefone, v.FuncaoDocenteFK, v.RegimeFK, v.Ativo, v.DataAdmissao, v.Morada, v.DepartamentoFk
FROM (VALUES
    (N'Prof. Ana Ferreira',      N'210000001', N'ana.ferreira@uni.pt',      N'910000001', N'ADJ', N'TI', 1, '2024-09-01', N'Rua da Universidade, 10', 1),
    (N'Prof. Bruno Silva',       N'210000002', N'bruno.silva@uni.pt',       N'910000002', N'CAT', N'TI', 1, '2023-09-01', N'Av. Central, 24',         1),
    (N'Prof. Carla Mendes',      N'210000003', N'carla.mendes@uni.pt',      N'910000003', N'AUX', N'TP', 1, '2025-02-01', N'Rua do Sol, 8',           2),
    (N'Prof. Diogo Costa',       N'210000004', N'diogo.costa@uni.pt',       N'910000004', N'ADJ', N'TI', 1, '2024-02-15', N'Travessa das Flores, 5',  2),
    (N'Prof. Elena Martins',     N'210000005', N'elena.martins@uni.pt',     N'910000005', N'ASS', N'TP', 1, '2025-09-01', N'Rua Nova, 42',            3),
    (N'Prof. Filipe Rocha',      N'210000006', N'filipe.rocha@uni.pt',      N'910000006', N'ADJ', N'TI', 1, '2022-09-01', N'Praça da República, 12',  3),
    (N'Prof. Helena Almeida',    N'210000007', N'helena.almeida@uni.pt',    N'910000007', N'CAT', N'TI', 1, '2021-10-01', N'Rua do Parque, 19',       4),
    (N'Prof. Igor Pereira',      N'210000008', N'igor.pereira@uni.pt',      N'910000008', N'AUX', N'TP', 1, '2026-01-10', N'Bairro Académico, 3',     4),
    (N'Prof. Joana Carvalho',    N'210000009', N'joana.carvalho@uni.pt',    N'910000009', N'ADJ', N'TI', 1, '2023-03-01', N'Rua das Escolas, 77',     5),
    (N'Prof. Luís Gonçalves',    N'210000010', N'luis.goncalves@uni.pt',    N'910000010', N'ASS', N'TI', 1, '2024-10-01', N'Alameda do Campus, 15',   5)
) AS v(Nome, Nif, Email, Telefone, FuncaoDocenteFK, RegimeFK, Ativo, DataAdmissao, Morada, DepartamentoFk)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Docente d WHERE d.Nif = v.Nif OR d.Email = v.Email
);

SELECT DocenteId, Nome, Nif, Ativo, DepartamentoFk
FROM dbo.Docente
ORDER BY DocenteId;