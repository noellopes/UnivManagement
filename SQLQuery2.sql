CREATE TABLE CarteirasDigitais (
    CarteiraDigitalId INT IDENTITY(1,1) PRIMARY KEY,
    Saldo DECIMAL(18,2) NOT NULL,
    Moeda NVARCHAR(10) NOT NULL,
    Ativo BIT NOT NULL,
    ClienteId INT NOT NULL
);