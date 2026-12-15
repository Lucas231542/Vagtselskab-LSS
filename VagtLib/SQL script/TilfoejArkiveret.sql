-- Udviklet af Ahmad Jakob Meshal
-- US5 og US19: En vagt bliver arkiveret i stedet for at blive slettet.
-- Kør scriptet på jeres egen database efter US1-US2-US3-US8.sql. Det kan køres flere gange uden fejl.

if col_length('vagter', 'Arkiveret') is null -- Hvis kolonnen ikke findes endnu
begin -- Start på if
    alter table vagter add Arkiveret bit not null constraint DF_vagter_Arkiveret default 0; -- 0 = aktiv vagt, 1 = arkiveret vagt
end -- Slut på if
go -- Kør det ovenfor
