-- Udviklet af Ahmad Jakob Meshal
-- Kør dette FØR holdets CreateTables.sql, hvis US1-US2-US3-US8.sql har været kørt før.
-- De nye tabeller peger på Bruger, og så kan holdets script ellers ikke slette Bruger.
IF COL_LENGTH('vagter', 'VagtbestillingId') IS NOT NULL ALTER TABLE vagter DROP CONSTRAINT FK_vagter_Vagtbestilling; -- Fjern koblingen fra vagter til bestilling
IF COL_LENGTH('vagter', 'VagtbestillingId') IS NOT NULL ALTER TABLE vagter DROP COLUMN VagtbestillingId; -- Fjern kolonnen fra vagter
IF COL_LENGTH('Tilmelding', 'AdministratorId') IS NOT NULL ALTER TABLE Tilmelding DROP CONSTRAINT FK_Tilmelding_Administrator; -- Fjern koblingen fra Tilmelding til Bruger
DROP TABLE IF EXISTS Bekraeftelse; -- Slet tabellen med bekræftelser
DROP TABLE IF EXISTS Fravaer; -- Slet tabellen med fravær
DROP TABLE IF EXISTS Vagtbestilling; -- Slet tabellen med bestillinger
