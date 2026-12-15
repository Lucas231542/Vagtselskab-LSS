// Udviklet af Ahmad Jakob Meshal (US8)
using System.Data.Common; // Fælles databaseklasser for SQL Server og MySQL

namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Henter én vagtrapport fra holdets tabel vagtRapport til den kunde, der ejer vagten.
    public class RapportvisningRepo : IRapportvisningRepo // Klassen følger interfacet
    { // Start på klassen
        private readonly DBConnecter _db; // Holdets klasse der giver forbindelsen til databasen

        public RapportvisningRepo(DBConnecter db) // Konstruktør: får DBConnecter fra Program.cs
        { // Start på konstruktøren
            _db = db; // Gemmer forbindelses-klassen
        } // Slut på konstruktøren

        public Rapportvisning? HentForKunde(int rapportId, int kundeId) // US8: "en side med den specifikke vagtrapport"
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen
                string sql = @"SELECT r.VagtRapportId, r.BrugerId, r.Rapport, r.OprettetTidspunkt, m.Navn AS SkrevetAf, -- kolonnerne der hentes
                                      v.VagtId, v.Dato, v.StartTid, v.SlutTid, v.Adresse, v.KundensOpgaveBeskrivelse, -- flere kolonner
                                      v.Virksomhed, v.LSSbeskrivelse, v.Krav, v.AntalMedarbejder, -- flere kolonner
                                      b.Id AS BestillingId, b.Status AS BestillingStatus, b.Bestillingsdato, k.BrugerId AS KundeId, k.Navn AS KundeNavn -- flere kolonner
                               FROM vagtRapport r -- tabellen der hentes fra
                               JOIN Bruger m ON m.BrugerId = r.BrugerId -- kobler Bruger på
                               JOIN vagter v ON v.VagtId = r.vagtId -- kobler vagter på
                               JOIN Vagtbestilling b ON b.Id = v.VagtbestillingId -- kobler Vagtbestilling på
                               JOIN Bruger k ON k.BrugerId = b.KundeId -- kobler Bruger på
                               WHERE r.VagtRapportId = @RapportId AND b.KundeId = @KundeId -- Sikkerhed: kun kundens egne rapporter
                               AND r.GodkendtAfAdmin IS NOT NULL"; // US8: kun rapporter som admin har godkendt
                using (DbCommand cmd = conn.LavKommando(sql)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@RapportId", rapportId); // Rapportens nummer fra adressen
                    cmd.Parameters.AddWithValue("@KundeId", kundeId); // Kunden der er logget ind
                    using (DbDataReader r = cmd.ExecuteReader()) // Kører SQL'en
                    { // Start på using
                        if (!r.Read()) // Ingen række fundet?
                        { // Start på if
                            return null; // Rapporten findes ikke, eller den er ikke kundens
                        } // Slut på if

                        Vagtbestilling bestilling = new Vagtbestilling // Bestillingen bag vagten
                        { // Start på objektet
                            Id = (int)r["BestillingId"], // Nummer
                            Status = (string)r["BestillingStatus"], // Status
                            Bestillingsdato = (DateTime)r["Bestillingsdato"], // Hvornår
                            KundeId = (int)r["KundeId"], // Kundens nummer
                            Kunde = new Kunde { Bruger = new Bruger { BrugerId = (int)r["KundeId"], Navn = (string)r["KundeNavn"], ErKunde = true } } // Kunden
                        }; // Slut på objektet

                        Vagtopgave opgave = new Vagtopgave // Opgaven rapporten handler om
                        { // Start på objektet
                            Vagt = new Vagt // Holdets vagt-objekt
                            { // Start på vagten
                                VagtId = (int)r["VagtId"], // Nummer
                                Dato = (DateTime)r["Dato"], // Dato
                                StartTid = (DateTime)r["StartTid"], // Starttid
                                SlutTid = (DateTime)r["SlutTid"], // Sluttid
                                Adresse = (string)r["Adresse"], // Adresse
                                KundensOpgaveBeskrivelse = (string)r["KundensOpgaveBeskrivelse"], // Kundens beskrivelse
                                Virksomhed = (string)r["Virksomhed"], // Holdets virksomhedsfelt
                                LSSBeskrivelse = (string)r["LSSbeskrivelse"], // LSS' beskrivelse
                                Krav = (string)r["Krav"], // Krav
                                AntalMedarbejder = (int)r["AntalMedarbejder"] // Antal
                            } // Slut på vagten
                        }; // Slut på objektet
                        bestilling.TilføjOpgave(opgave); // Kobler opgave og bestilling sammen

                        return new Rapportvisning // Laver det kunden skal se
                        { // Start på objektet
                            VagtRapport = new VagtRapport // Holdets rapport-objekt
                            { // Start på rapporten
                                VagtRapportId = (int)r["VagtRapportId"], // Nummer
                                VagtId = opgave.Id, // Hvilken vagt
                                BrugerId = (int)r["BrugerId"], // Hvem der skrev den
                                Rapport = (string)r["Rapport"] // Teksten
                            }, // Slut på rapporten
                            OprettetTidspunkt = (DateTime)r["OprettetTidspunkt"], // Hvornår
                            SkrevetAf = (string)r["SkrevetAf"], // Medarbejderens navn
                            Vagtopgave = opgave // Opgaven
                        }; // Slut på objektet
                    } // Slut på using
                } // Slut på using
            } // Slut på using
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
