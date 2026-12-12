-- Lavet af Ahmad Jakob Meshal
-- Dette script tilføjer de nye kolonner til en database der allerede findes
-- Det kan køres flere gange uden at give fejl
-- Vælg jeres egen database før I kører scriptet

-- Tjek om kolonnen OprettetTidspunkt mangler i tabellen VagtRapport
if col_length('VagtRapport', 'OprettetTidspunkt') is null
-- Start på det der skal ske hvis kolonnen mangler
begin
    -- Tilføj kolonnen OprettetTidspunkt med dags dato som standard
    alter table VagtRapport add OprettetTidspunkt datetime not null default getdate();
-- Slut på if
end
-- Afslut batchen
go

-- Tjek om kolonnen LaestAfAdmin mangler i tabellen VagtRapport
if col_length('VagtRapport', 'LaestAfAdmin') is null
-- Start på det der skal ske hvis kolonnen mangler
begin
    -- Tilføj kolonnen LaestAfAdmin som må være tom (null = ikke læst endnu)
    alter table VagtRapport add LaestAfAdmin datetime null;
-- Slut på if
end
-- Afslut batchen
go
