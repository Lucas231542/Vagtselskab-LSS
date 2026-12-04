Drop Table if exists VagtRapport
Drop Table if exists Tilmelding
Drop Table if exists VagtOpgave
Drop Table if exists Vagter
Drop Table if exists Fravaer
Drop Table if exists Bekraeftelse
Drop Table if exists Vagtbestilling
Drop Table if exists Bruger
CREATE TABLE Vagter
(
    VagtId INT IDENTITY(1,1) PRIMARY KEY,
    Virksomhed NVARCHAR(100),
    StartTid DATETIME NOT NULL,
    SlutTid DATETIME NOT NULL,
    Adresse NVARCHAR(200),
    KundensOpgaveBeskrivelse NVARCHAR(MAX),
    LSSBeskrivelse NVARCHAR(MAX), 
    Krav NVARCHAR(MAX),
    AntalMedarbejder INT
);

