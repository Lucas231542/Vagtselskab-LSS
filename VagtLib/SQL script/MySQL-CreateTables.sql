-- Samme tabeller som SQL Server-udgaven, men til MySQL (MAMP / phpMyAdmin).
-- as_ci: skelner ikke mellem store og små bogstaver, men skelner mellem f.eks. a og å (som SQL Server).
CREATE DATABASE IF NOT EXISTS LSS CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_as_ci;
USE LSS;

CREATE TABLE Bruger (
    BrugerId INT AUTO_INCREMENT PRIMARY KEY,
    Navn VARCHAR(255) NOT NULL,
    Email VARCHAR(255) NOT NULL,
    Brugernavn VARCHAR(255) NOT NULL,
    Adgangskode VARCHAR(255) NOT NULL,
    Telefonnummer VARCHAR(20) NOT NULL,
    ErLeder TINYINT(1) NOT NULL,
    ErMedarbejder TINYINT(1) NOT NULL,
    ErKunde TINYINT(1) NOT NULL
);

-- Kundens bestilling
CREATE TABLE Vagtbestilling (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KundeId INT NOT NULL,
    Bestillingsdato DATETIME NOT NULL,
    Status VARCHAR(20) NOT NULL, -- Afventer, Bekræftet eller Annulleret
    CONSTRAINT FK_Vagtbestilling_Kunde FOREIGN KEY (KundeId) REFERENCES Bruger(BrugerId)
);

CREATE TABLE vagter (
    vagtId INT AUTO_INCREMENT PRIMARY KEY,
    Dato DATETIME NOT NULL,
    starttid DATETIME NOT NULL,
    sluttid DATETIME NOT NULL,
    adresse VARCHAR(50) NOT NULL,
    KundensOpgaveBeskrivelse VARCHAR(100) NOT NULL,
    Virksomhed VARCHAR(50) NOT NULL,
    LSSbeskrivelse VARCHAR(100) NOT NULL,
    Krav VARCHAR(100) NOT NULL,
    AntalMedarbejder INT NOT NULL,
    VagtbestillingId INT NULL,
    CONSTRAINT FK_vagter_Vagtbestilling FOREIGN KEY (VagtbestillingId) REFERENCES Vagtbestilling(Id)
);

CREATE TABLE vagtRapport (
    VagtRapportId INT AUTO_INCREMENT PRIMARY KEY,
    vagtId INT NOT NULL,
    BrugerId INT NOT NULL,
    Rapport VARCHAR(500) NOT NULL,
    OprettetTidspunkt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_vagtRapport_Bruger FOREIGN KEY (BrugerId) REFERENCES Bruger(BrugerId),
    CONSTRAINT FK_vagtRapport_vagter FOREIGN KEY (vagtId) REFERENCES vagter(vagtId)
);

-- Hvilken medarbejder der er sat på hvilken vagt
CREATE TABLE Tilmelding (
    VagtId INT NOT NULL,
    BrugerId INT NOT NULL,
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Tildelingsdato DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Status VARCHAR(20) NOT NULL DEFAULT 'Aktiv',
    AdministratorId INT NULL,
    CONSTRAINT UQ_Tilmelding_Vagt_Bruger UNIQUE (VagtId, BrugerId),
    CONSTRAINT FK_Tilmelding_vagter FOREIGN KEY (VagtId) REFERENCES vagter(vagtId),
    CONSTRAINT FK_Tilmelding_Bruger FOREIGN KEY (BrugerId) REFERENCES Bruger(BrugerId),
    CONSTRAINT FK_Tilmelding_Administrator FOREIGN KEY (AdministratorId) REFERENCES Bruger(BrugerId)
);

-- LSS' bekræftelse af en bestilling (højst én pr. bestilling)
CREATE TABLE Bekraeftelse (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    VagtbestillingId INT NOT NULL UNIQUE,
    AdministratorId INT NOT NULL,
    Afsendelsesdato DATETIME NULL, -- Tom indtil den er sendt
    CONSTRAINT FK_Bekraeftelse_Vagtbestilling FOREIGN KEY (VagtbestillingId) REFERENCES Vagtbestilling(Id),
    CONSTRAINT FK_Bekraeftelse_Administrator FOREIGN KEY (AdministratorId) REFERENCES Bruger(BrugerId)
);

-- Fridage og ferie
CREATE TABLE Fravaer (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    MedarbejderId INT NOT NULL,
    Type VARCHAR(20) NOT NULL,
    Startdato DATE NOT NULL,
    Slutdato DATE NOT NULL,
    Status VARCHAR(20) NOT NULL,
    CONSTRAINT FK_Fravaer_Medarbejder FOREIGN KEY (MedarbejderId) REFERENCES Bruger(BrugerId)
);
