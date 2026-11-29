-- Udviklet af Ahmad Jakob Meshal
-- Ekstra testdata til US1, US2, US3 og US8. Kundetyperne følger rapportens kundesegment:
-- barer, natklubber, eventarrangører og virksomheder (her et hotel).
-- Kør EFTER US1-US2-US3-US8.sql. Alle nye konti har adgangskoden 1234.

IF EXISTS (SELECT 1 FROM Bruger WHERE Brugernavn = 'camillal') -- Er de ekstra data allerede lagt ind?
BEGIN -- Start på blokken
    PRINT 'Ekstra testdata findes allerede - intet tilføjet.'; -- Besked i stedet for dobbelte rækker
    RETURN; -- Stop scriptet her
END; -- Slut på blokken

-- Nye brugere: én administrator, fem medarbejdere og fire kunder
INSERT INTO Bruger (Navn, Email, Brugernavn, Adgangskode, Telefonnummer, ErLeder, ErMedarbejder, ErKunde) VALUES -- Kolonnerne i holdets tabel
(N'Camilla Lund', 'camilla.lund@lss.dk', 'camillal', '1234', '26483915', 1, 0, 0), -- Driftsleder (administrator)
(N'Fatima Yilmaz', 'fatima.yilmaz@lss.dk', 'fatimay', '1234', '50217736', 0, 1, 0), -- Medarbejder
(N'Rasmus Kjær', 'rasmus.kjaer@lss.dk', 'rasmusk', '1234', '61594208', 0, 1, 0), -- Medarbejder
(N'Nikolaj Bruun', 'nikolaj.bruun@lss.dk', 'nikolajb', '1234', '29846130', 0, 1, 0), -- Medarbejder
(N'Line Thomsen', 'line.thomsen@lss.dk', 'linet', '1234', '42370581', 0, 1, 0), -- Medarbejder
(N'Ali Hassan', 'ali.hassan@lss.dk', 'alih', '1234', '31708264', 0, 1, 0), -- Medarbejder
(N'Bar Klosteret', 'drift@barklosteret.dk', 'kunde4', '1234', '55770342', 0, 0, 1), -- Kunde: bar
(N'Natklubben Lyset', 'booking@natklubbenlyset.dk', 'kunde5', '1234', '55781926', 0, 0, 1), -- Kunde: natklub
(N'Sydsjællands Event ApS', 'info@sydsjaellandsevent.dk', 'kunde6', '1234', '70254817', 0, 0, 1), -- Kunde: eventarrangør
(N'Hotel Fjordgården', 'reception@hotelfjordgaarden.dk', 'kunde7', '1234', '55443109', 0, 0, 1); -- Kunde: hotel

DECLARE @lars INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'larsj'); -- Administrator fra holdets data
DECLARE @camilla INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'camillal'); -- Ny administrator
DECLARE @fatima INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'fatimay'); -- Medarbejder
DECLARE @rasmus INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'rasmusk'); -- Medarbejder
DECLARE @nikolaj INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'nikolajb'); -- Medarbejder
DECLARE @line INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'linet'); -- Medarbejder
DECLARE @ali INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'alih'); -- Medarbejder
DECLARE @bar INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'kunde4'); -- Bar Klosteret
DECLARE @klub INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'kunde5'); -- Natklubben Lyset
DECLARE @event INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'kunde6'); -- Sydsjællands Event ApS
DECLARE @hotel INT = (SELECT BrugerId FROM Bruger WHERE Brugernavn = 'kunde7'); -- Hotel Fjordgården

-- Bestillinger
DECLARE @bBar1 INT, @bKlub INT, @bEvent INT, @bHotel INT, @bBar2 INT; -- Pladser til de nye numre
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@bar, '2026-10-29 14:22', N'Bekræftet'); SET @bBar1 = SCOPE_IDENTITY(); -- Fast dørmand fredage
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@klub, '2026-11-03 11:05', N'Bekræftet'); SET @bKlub = SCOPE_IDENTITY(); -- Natklubbens lørdage
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@event, '2026-11-18 10:12', N'Bekræftet'); SET @bEvent = SCOPE_IDENTITY(); -- Julefrokost og nytårsløb
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@hotel, '2026-11-26 13:58', N'Afventer'); SET @bHotel = SCOPE_IDENTITY(); -- Nytårsaften på hotellet
INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@bar, '2026-11-27 09:30', N'Afventer'); SET @bBar2 = SCOPE_IDENTITY(); -- Lillejuleaften i baren

-- Bekræftelser fra LSS (de to sidste bestillinger venter stadig)
INSERT INTO Bekraeftelse (VagtbestillingId, AdministratorId, Afsendelsesdato) VALUES -- Kolonnerne
(@bBar1, @lars, '2026-10-30 09:15'), -- Bar Klosteret bekræftet næste morgen
(@bKlub, @camilla, '2026-11-03 16:40'), -- Natklubben bekræftet samme dag
(@bEvent, @camilla, '2026-11-19 08:47'); -- Eventet bekræftet dagen efter

-- Vagter (adresserne er brugt til at finde vagterne igen længere nede)
INSERT INTO vagter (Dato, StartTid, SlutTid, Adresse, KundensOpgaveBeskrivelse, Virksomhed, LSSbeskrivelse, Krav, AntalMedarbejder, VagtbestillingId) VALUES -- Kolonnerne
('2026-11-06', '2026-11-06 22:00', '2026-11-07 03:00', N'Ringstedgade 21, Næstved', N'Dørmand fredag aften', N'Bar Klosteret', N'ID-kontrol og ro ved indgangen', N'Vagtkort og erfaring fra nattelivet', 2, @bBar1), -- Afsluttet
('2026-11-13', '2026-11-13 22:00', '2026-11-14 03:00', N'Ringstedgade 21, Næstved', N'Dørmand fredag aften', N'Bar Klosteret', N'ID-kontrol og ro ved indgangen', N'Vagtkort og erfaring fra nattelivet', 2, @bBar1), -- Afsluttet
('2026-11-27', '2026-11-27 22:00', '2026-11-28 03:00', N'Ringstedgade 21, Næstved', N'Dørmand fredag aften', N'Bar Klosteret', N'ID-kontrol og ro ved indgangen', N'Vagtkort og erfaring fra nattelivet', 2, @bBar1), -- Afsluttet
('2026-12-04', '2026-12-04 22:00', '2026-12-05 03:00', N'Ringstedgade 21, Næstved', N'Dørmand fredag aften', N'Bar Klosteret', N'ID-kontrol og ro ved indgangen', N'Vagtkort og erfaring fra nattelivet', 2, @bBar1), -- Kommende, 1 af 2
('2026-12-11', '2026-12-11 22:00', '2026-12-12 03:00', N'Ringstedgade 21, Næstved', N'Dørmand fredag aften', N'Bar Klosteret', N'ID-kontrol og ro ved indgangen', N'Vagtkort og erfaring fra nattelivet', 2, @bBar1), -- Kommende, ingen endnu
('2026-11-07', '2026-11-07 23:00', '2026-11-08 05:00', N'Axeltorv 7, Næstved', N'Sikkerhed lørdag nat', N'Natklubben Lyset', N'Indgang, garderobe og runderinger', N'Vagtkort, førstehjælp', 3, @bKlub), -- Afsluttet
('2026-11-28', '2026-11-28 23:00', '2026-11-29 05:00', N'Axeltorv 7, Næstved', N'Sikkerhed lørdag nat', N'Natklubben Lyset', N'Indgang, garderobe og runderinger', N'Vagtkort, førstehjælp', 3, @bKlub), -- Afsluttet i nat
('2026-12-19', '2026-12-19 23:00', '2026-12-20 05:00', N'Axeltorv 7, Næstved', N'Sikkerhed lørdag nat (juletema)', N'Natklubben Lyset', N'Indgang, garderobe og runderinger', N'Vagtkort, førstehjælp', 3, @bKlub), -- Kommende, fuldt bemandet
('2026-12-18', '2026-12-18 18:00', '2026-12-19 01:30', N'Ved Fjorden 3, Næstved', N'Julefrokost for 300 gæster', N'Sydsjællands Event ApS', N'Adgangskontrol, garderobe og udgang', N'Erfaring med større arrangementer', 4, @bEvent), -- Kommende, 2 af 4
('2027-01-01', '2027-01-01 10:00', '2027-01-01 14:00', N'Byparken, Næstved', N'Nytårsløb 5 km', N'Sydsjællands Event ApS', N'Rutevagter og førstehjælp', N'Førstehjælpsbevis', 2, @bEvent), -- Kommende, ingen endnu
('2026-12-31', '2026-12-31 21:00', '2027-01-01 04:00', N'Strandvejen 19, Karrebæksminde', N'Nytårsaften for hotellets gæster', N'Hotel Fjordgården', N'Ro i festsalen og ved fyrværkeri', N'Konflikthåndtering', 2, @bHotel), -- Afventer bekræftelse
('2026-12-23', '2026-12-23 21:00', '2026-12-24 02:00', N'Ringstedgade 21, Næstved', N'Lillejuleaften', N'Bar Klosteret', N'ID-kontrol og ro ved indgangen', N'Vagtkort og erfaring fra nattelivet', 2, @bBar2); -- Afventer bekræftelse

DECLARE @bar0611 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-06 22:00'); -- Bar 6. november
DECLARE @bar1311 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-13 22:00'); -- Bar 13. november
DECLARE @bar2711 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-27 22:00'); -- Bar 27. november
DECLARE @bar0412 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-12-04 22:00'); -- Bar 4. december
DECLARE @klub0711 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-07 23:00'); -- Natklub 7. november
DECLARE @klub2811 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-11-28 23:00'); -- Natklub 28. november
DECLARE @klub1912 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-12-19 23:00'); -- Natklub 19. december
DECLARE @jul1812 INT = (SELECT VagtId FROM vagter WHERE StartTid = '2026-12-18 18:00'); -- Julefrokost 18. december

-- Tildelinger (Tilmelding) med hvem der tildelte og hvornår
INSERT INTO Tilmelding (VagtId, BrugerId, Tildelingsdato, Status, AdministratorId) VALUES -- Kolonnerne
(@bar0611, @nikolaj, '2026-10-30 10:02', 'Aktiv', @lars), -- Nikolaj i baren 6/11
(@bar0611, @ali, '2026-10-30 10:04', 'Aktiv', @lars), -- Ali i baren 6/11
(@bar1311, @nikolaj, '2026-11-05 13:47', 'Aktiv', @lars), -- Nikolaj i baren 13/11
(@bar1311, @fatima, '2026-11-05 13:49', 'Aktiv', @lars), -- Fatima i baren 13/11
(@bar2711, @ali, '2026-11-20 09:31', 'Aktiv', @camilla), -- Ali i baren 27/11
(@bar2711, @rasmus, '2026-11-20 09:33', 'Aktiv', @camilla), -- Rasmus i baren 27/11
(@bar0412, @nikolaj, '2026-11-26 15:12', 'Aktiv', @camilla), -- Nikolaj i baren 4/12 (mangler én)
(@klub0711, @rasmus, '2026-11-04 08:55', 'Aktiv', @camilla), -- Rasmus i natklubben 7/11
(@klub0711, @line, '2026-11-04 08:56', 'Aktiv', @camilla), -- Line i natklubben 7/11
(@klub0711, @ali, '2026-11-04 08:58', 'Aktiv', @camilla), -- Ali i natklubben 7/11
(@klub2811, @rasmus, '2026-11-21 11:20', 'Aktiv', @camilla), -- Rasmus i natklubben 28/11
(@klub2811, @line, '2026-11-21 11:21', 'Aktiv', @camilla), -- Line i natklubben 28/11
(@klub2811, @fatima, '2026-11-21 11:23', 'Aktiv', @camilla), -- Fatima i natklubben 28/11
(@klub1912, @line, '2026-11-25 14:06', 'Aktiv', @camilla), -- Line i natklubben 19/12
(@klub1912, @fatima, '2026-11-25 14:07', 'Aktiv', @camilla), -- Fatima i natklubben 19/12
(@klub1912, @nikolaj, '2026-11-25 14:09', 'Aktiv', @camilla), -- Nikolaj i natklubben 19/12 (nu fuld)
(@jul1812, @ali, '2026-11-24 10:40', 'Aktiv', @lars), -- Ali til julefrokosten (hans fridag blev annulleret)
(@jul1812, @fatima, '2026-11-24 10:42', 'Aktiv', @lars); -- Fatima til julefrokosten (mangler to)

-- Vagtrapporter skrevet kort efter vagtens slut
INSERT INTO vagtRapport (vagtId, BrugerId, Rapport, OprettetTidspunkt) VALUES -- Kolonnerne
(@bar0611, @nikolaj, N'Travl fredag med kø fra kl. 23. Afviste tre gæster uden gyldigt ID. En gæst blev vist ud kl. 01.40 efter uro ved baren og gik frivilligt. Ingen skader.', '2026-11-07 03:18'), -- Nikolajs rapport
(@bar1311, @fatima, N'Rolig aften med ID-kontrol ved døren. En gæst faldt på trappen ved udgangen og fik is på knæet. En ven fulgte ham hjem. Bartenderen er orienteret om den glatte trappe.', '2026-11-14 03:09'), -- Fatimas rapport
(@bar2711, @ali, N'Fuldt hus fra midnat. Kort skænderi mellem to gæster ved udgangen kl. 02.15, som blev løst ved en rolig snak. Politiet var ikke involveret.', '2026-11-28 03:24'), -- Alis rapport
(@klub0711, @line, N'Indgangskontrol og runderinger på dansegulvet. Fandt en efterladt jakke med pung, som blev afleveret i garderoben og noteret. Én gæst afvist på grund af beruselse.', '2026-11-08 05:22'), -- Lines rapport
(@klub0711, @rasmus, N'Stod ved garderoben og bagindgangen. Ingen forsøg på at komme ind ad bagdøren. Lukkede og låste kl. 05.10 sammen med natklubbens manager.', '2026-11-08 05:40'), -- Rasmus' rapport (to rapporter på samme vagt)
(@klub2811, @rasmus, N'God stemning hele natten. Kl. 03.05 ringede vi 112 for en gæst med kraftig beruselse, og vi holdt ham i sideleje til ambulancen kom. Resten af natten uden hændelser.', '2026-11-29 05:31'); -- Rasmus' rapport fra i nat

-- Fravær (bruges af reglen i US2)
INSERT INTO Fravaer (MedarbejderId, Type, Startdato, Slutdato, Status) VALUES -- Kolonnerne
(@rasmus, N'Ferie', '2026-12-21', '2027-01-03', N'Godkendt'), -- Rasmus holder juleferie
(@line, N'Fridag', '2026-12-11', '2026-12-11', N'Registreret'), -- Line har fri 11. december
(@ali, N'Fridag', '2026-12-18', '2026-12-18', N'Annulleret'); -- Alis fridag blev aflyst, så han kan tage julefrokosten
