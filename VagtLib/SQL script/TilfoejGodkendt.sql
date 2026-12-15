-- Udviklet af Ahmad Jakob Meshal
-- US8: En vagtrapport skal godkendes af admin, før kunden kan se den.
-- Scriptet kan køres flere gange uden fejl.

use Vagtselskab -- Vælger databasen
go

if col_length('vagtRapport', 'GodkendtAfAdmin') is null -- Findes kolonnen ikke endnu?
begin
    alter table vagtRapport add GodkendtAfAdmin datetime null; -- Ny kolonne. Tom (null) = ikke godkendt endnu
    exec('update vagtRapport set GodkendtAfAdmin = OprettetTidspunkt'); -- De gamle rapporter godkendes med det samme, så kunderne ikke mister dem
end
go
