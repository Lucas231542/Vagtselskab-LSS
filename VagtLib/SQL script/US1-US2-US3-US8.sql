-- Udviklet af Ahmad Jakob Meshal (US1, US2, US3 og US8)
-- Tilføjelser til holdets database, så den passer med klassediagrammet og domænemodellen.
-- Holdets tabeller ændres ikke - der lægges kun nye kolonner bagerst og nye tabeller til.
-- Rækkefølge: 1) NulstilUS-tabeller.sql (kun hvis databasen har været brugt før)
--             2) holdets CreateTables.sql  3) holdets InsertData.sql  4) dette script
--             5) EkstraTestdata.sql (flere kunder, medarbejdere, vagter og rapporter)

-- Fjern denne fils egne tabeller, hvis scriptet køres igen
IF COL_LENGTH('vagter', 'VagtbestillingId') IS NOT NULL ALTER TABLE vagter DROP CONSTRAINT FK_vagter_Vagtbestilling; -- Fjern koblingen fra vagter til bestilling
IF COL_LENGTH('vagter', 'VagtbestillingId') IS NOT NULL ALTER TABLE vagter DROP COLUMN VagtbestillingId; -- Fjern kolonnen fra vagter
DROP TABLE IF EXISTS Bekraeftelse; -- Slet tabellen med bekræftelser
DROP TABLE IF EXISTS Fravaer; -- Slet tabellen med fravær
DROP TABLE IF EXISTS Vagtbestilling; -- Slet tabellen med bestillinger
GO

-- Vagttildeling (klassediagrammet) = holdets tabel Tilmelding med de manglende felter
IF COL_LENGTH('Tilmelding', 'Id') IS NULL ALTER TABLE Tilmelding ADD Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tilmelding PRIMARY KEY; -- Nummer til hver tildeling
IF COL_LENGTH('Tilmelding', 'Tildelingsdato') IS NULL ALTER TABLE Tilmelding ADD Tildelingsdato DATETIME NOT NULL CONSTRAINT DF_Tilmelding_Dato DEFAULT GETDATE(); -- Hvornår tildelingen blev lavet
IF COL_LENGTH('Tilmelding', 'Status') IS NULL ALTER TABLE Tilmelding ADD Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Tilmelding_Status DEFAULT 'Aktiv'; -- Tildelingens status
IF COL_LENGTH('Tilmelding', 'AdministratorId') IS NULL ALTER TABLE Tilmelding ADD AdministratorId INT NULL CONSTRAINT FK_Tilmelding_Administrator REFERENCES Bruger(BrugerId); -- Administratoren der lavede tildelingen
GO

-- Samme medarbejder må ikke stå på samme vagt to gange
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Tilmelding_Vagt_Bruger') CREATE UNIQUE INDEX UQ_Tilmelding_Vagt_Bruger ON Tilmelding (VagtId, BrugerId); -- Regel i databasen
-- Vagtrapport (klassediagrammet) har et OprettetTidspunkt
IF COL_LENGTH('vagtRapport', 'OprettetTidspunkt') IS NULL ALTER TABLE vagtRapport ADD OprettetTidspunkt DATETIME NOT NULL CONSTRAINT DF_vagtRapport_Oprettet DEFAULT GETDATE(); -- Hvornår rapporten blev skrevet
GO

-- Vagtbestilling: "Kunde opretter Vagtbestilling" (1 til 0..*)
CREATE TABLE Vagtbestilling ( -- Ny tabel
    Id INT IDENTITY(1,1) PRIMARY KEY, -- Bestillingens nummer
    KundeId INT NOT NULL REFERENCES Bruger(BrugerId), -- Kunden (en bruger med ErKunde = 1)
    Bestillingsdato DATETIME NOT NULL, -- Hvornår kunden bestilte
    Status NVARCHAR(20) NOT NULL -- Afventer, Bekræftet eller Annulleret
); -- Slut på tabellen

-- Bekræftelse: "Vagtbestilling har Bekræftelse" (1 til 0..1), "Administrator sender Bekræftelse"
CREATE TABLE Bekraeftelse ( -- Ny tabel
    Id INT IDENTITY(1,1) PRIMARY KEY, -- Bekræftelsens nummer
    VagtbestillingId INT NOT NULL UNIQUE REFERENCES Vagtbestilling(Id), -- Højst én bekræftelse pr. bestilling
    AdministratorId INT NOT NULL REFERENCES Bruger(BrugerId), -- Administratoren der sender den
    Afsendelsesdato DATETIME NULL -- Tom indtil den er sendt
); -- Slut på tabellen

-- Fravær: "Medarbejder har Fravær" (1 til 0..*)
CREATE TABLE Fravaer ( -- Ny tabel
    Id INT IDENTITY(1,1) PRIMARY KEY, -- Fraværets nummer
    MedarbejderId INT NOT NULL REFERENCES Bruger(BrugerId) ON DELETE CASCADE, -- Medarbejderen der har fri
    Type NVARCHAR(20) NOT NULL, -- Fridag eller Ferie
    Startdato DATE NOT NULL, -- Første fridag
    Slutdato DATE NOT NULL, -- Sidste fridag
    Status NVARCHAR(20) NOT NULL -- Registreret, Godkendt eller Annulleret
); -- Slut på tabellen

-- "Vagtbestilling indeholder Vagtopgave": vagter får en kobling til bestillingen
ALTER TABLE vagter ADD VagtbestillingId INT NULL CONSTRAINT FK_vagter_Vagtbestilling REFERENCES Vagtbestilling(Id); -- Kan være tom for gamle vagter
GO

-- ===== Testdata til US1, US2, US3 og US8 =====
-- Id'er slås op ud fra brugernavn og starttid, så scriptet virker uanset hvilke numre holdets data har fået.

-- Flere brugere til at teste med (kode 1234 som holdets brugere)
INSERT INTO Bruger (Navn, Email, Brugernavn, Adgangskode, Telefonnummer, ErLeder, ErMedarbejder, ErKunde) -- Kolonnerne i holdets tabel
SELECT v.Navn, v.Email, v.Brugernavn, '1234', v.Tlf, 0, v.Med, v.Kun -- Værdierne nedenfor
FROM (VALUES -- Listen med nye brugere
    (N'Sara Ali', 'sara.ali@lss.dk', 'saraa', '42617390', 1, 0), -- Medarbejder
    (N'Oliver Madsen', 'oliver.madsen@lss.dk', 'oliverm', '51380294', 1, 0), -- Medarbejder
    (N'Arena Næstved', 'booking@arenanaestved.dk', 'kunde2', '55722610', 0, 1), -- Kunde
    (N'Bageriet Søndergade', 'kontakt@bagerietsondergade.dk', 'kunde3', '55734418', 0, 1) -- Kunde uden bestillinger
) AS v (Navn, Email, Brugernavn, Tlf, Med, Kun) -- Navne på kolonnerne i listen
WHERE NOT EXISTS (SELECT 1 FROM Bruger b WHERE b.Brugernavn = v.Brugernavn); -- Kun hvis brugeren ikke findes i forvejen

DECLARE @lars INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'larsj'); -- Administratoren
DECLARE @mikkel INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'mikkelh'); -- Medarbejder
DECLARE @emma INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'emman'); -- Medarbejder
DECLARE @jonas INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'jonasp'); -- Medarbejder
DECLARE @sara INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'saraa'); -- Medarbejder
DECLARE @oliver INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'oliverm'); -- Medarbejder
DECLARE @di INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'kunde1'); -- Kunden Dansk Industri
DECLARE @arena INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'kunde2'); -- Kunden Arena Næstved

-- Bestillinger fra kunderne
DECLARE @b1 INT, @b2 INT, @b3 INT, @b4 INT; -- Pladser til de nye bestillingers numre
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@di, '2026-11-06 10:14', N'Bekræftet'); SET @b1 = SCOPE_IDENTITY(); -- Dansk Industri, bekræftet
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@arena, '2026-11-11 13:37', N'Bekræftet'); SET @b2 = SCOPE_IDENTITY(); -- Arena Næstved, bekræftet
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@arena, '2026-11-24 08:51', N'Afventer'); SET @b3 = SCOPE_IDENTITY(); -- Arena Næstved, venter på LSS
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@di, '2026-11-27 15:03', N'Afventer'); SET @b4 = SCOPE_IDENTITY(); -- Dansk Industri, venter på LSS

-- LSS' bekræftelser af de to første bestillinger
INSERT INTO Bekraeftelse (VagtbestillingId, AdministratorId, Afsendelsesdato) VALUES (@b1, @lars, '2026-11-06 14:25'); -- Sendt samme eftermiddag
INSERT INTO Bekraeftelse (VagtbestillingId, AdministratorId, Afsendelsesdato) VALUES (@b2, @lars, '2026-11-12 09:08'); -- Sendt næste morgen

-- Holdets tre vagter kobles til bestillinger ud fra starttid
UPDATE vagter SET VagtbestillingId = @b1 WHERE StartTid IN ('2026-12-01 08:00', '2026-12-10 18:00'); -- Nørregade og Grønnegade hører til Dansk Industri
UPDATE vagter SET VagtbestillingId = @b2 WHERE StartTid = '2026-12-05 16:00'; -- Koncerten hører til Arena Næstved

-- Nye vagter (to afsluttede med rapport og to kommende)
INSERT INTO vagter (Dato, StartTid, SlutTid, Adresse, KundensOpgaveBeskrivelse, Virksomhed, LSSbeskrivelse, Krav, AntalMedarbejder, VagtbestillingId) VALUES -- Kolonnerne i holdets tabel + den nye kobling
('2026-11-14', '2026-11-14 22:00', '2026-11-15 06:00', N'Industrivej 4, Næstved', N'Nattevagt på lager', N'Dansk Industri', N'Rundering hver anden time og kontrol af porte', N'Mødestabil', 1, @b1), -- Afsluttet nattevagt
('2026-11-21', '2026-11-21 17:30', '2026-11-21 23:30', N'Arena Næstved', N'Sikkerhed ved håndboldkamp', N'Arena Næstved', N'Indgangskontrol og tilskuerområde', N'Erfaring med arrangementer', 3, @b2), -- Afsluttet håndboldkamp
('2026-12-12', '2026-12-12 15:00', '2026-12-12 23:30', N'Arena Næstved', N'Julekoncert', N'Arena Næstved', N'Billetkontrol og patruljering', N'Erfaring med arrangementer', 3, @b3), -- Kommende julekoncert
('2026-12-31', '2026-12-31 20:00', '2027-01-01 03:00', N'Grønnegade 8, Næstved', N'Nytårsfest for ansatte', N'Dansk Industri', N'Dørkontrol og garderobe', N'Konflikthåndtering', 3, @b4); -- Kommende nytårsfest

DECLARE @nat INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-14 22:00'); -- Nattevagten
DECLARE @haand INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-21 17:30'); -- Håndboldkampen
DECLARE @fest INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-12-10 18:00'); -- Holdets firmafest

-- Tildelinger (kun hvis holdets data ikke allerede har dem)
INSERT INTO Tilmelding (VagtId, BrugerId, Tildelingsdato, Status, AdministratorId) -- Kolonnerne i Tilmelding
SELECT t.VagtId, t.BrugerId, t.Dato, 'Aktiv', @lars -- Værdierne nedenfor
FROM (VALUES -- Listen med tildelinger
    (@nat, @sara, CAST('2026-11-07 09:42' AS DATETIME)), -- Sara på nattevagten
    (@haand, @emma, CAST('2026-11-12 11:20' AS DATETIME)), -- Emma på håndboldkampen
    (@haand, @jonas, CAST('2026-11-12 11:21' AS DATETIME)), -- Jonas på håndboldkampen
    (@haand, @oliver, CAST('2026-11-13 16:05' AS DATETIME)), -- Oliver på håndboldkampen
    (@fest, @mikkel, CAST('2026-11-25 10:31' AS DATETIME)) -- Mikkel på firmafesten
) AS t (VagtId, BrugerId, Dato) -- Navne på kolonnerne i listen
WHERE t.VagtId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Tilmelding x WHERE x.VagtId = t.VagtId AND x.BrugerId = t.BrugerId); -- Undgå dobbelte rækker

-- Rapporter fra de afsluttede vagter (US8)
INSERT INTO vagtRapport (vagtId, BrugerId, Rapport, OprettetTidspunkt) VALUES -- Kolonnerne i holdets tabel + tidspunkt
(@nat, @sara, N'Rolig nat. Ved runderingen kl. 02.10 stod porten ved rampe 3 på klem. Den blev lukket og låst, og der var ingen tegn på indbrud. Resten af natten forløb uden hændelser.', '2026-11-15 06:12'), -- Saras rapport
(@haand, @emma, N'Kampen forløb stille og roligt. Én tilskuer blev vist ud i pausen på grund af beruselse. Ingen skader og ingen øvrige hændelser.', '2026-11-21 23:47'); -- Emmas rapport

-- Fravær, som US2 skal respektere
INSERT INTO Fravaer (MedarbejderId, Type, Startdato, Slutdato, Status) VALUES -- Kolonnerne i Fravaer
(@jonas, N'Ferie', '2026-12-09', '2026-12-11', N'Godkendt'), -- Jonas holder ferie 9.-11. december
(@oliver, N'Fridag', '2026-12-12', '2026-12-12', N'Registreret'); -- Oliver har fri 12. december
GO
