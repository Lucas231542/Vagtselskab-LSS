-- Udviklet af Ahmad Jakob Meshal
-- US9: Tabellen Feedback står kun i CreateTables.sql. Dette script laver den i en database, der allerede findes.
-- Scriptet kan køres flere gange uden fejl.

use Vagtselskab -- Vælger databasen
go

if object_id('Feedback') is null -- Findes tabellen ikke endnu?
begin
    CREATE TABLE Feedback ( -- Samme tabel som i CreateTables.sql
        FeedbackId INT IDENTITY(1,1) PRIMARY KEY, -- Nummer der tæller op af sig selv
        VagtRapportId INT NOT NULL, -- Hvilken rapport feedbacken handler om
        BrugerId INT NOT NULL, -- Hvem der skrev feedbacken
        Tekst NVARCHAR(1000) NOT NULL, -- Selve feedbacken
        OprettetTidspunkt DATETIME NOT NULL DEFAULT GETDATE(), -- Hvornår den blev skrevet
        FOREIGN KEY (VagtRapportId) REFERENCES VagtRapport(VagtRapportId), -- Skal pege på en rigtig rapport
        FOREIGN KEY (BrugerId) REFERENCES Bruger(BrugerId) ON DELETE CASCADE -- Skal pege på en rigtig bruger
    );
end
go
