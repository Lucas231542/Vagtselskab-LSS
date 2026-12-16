// Udviklet af Ahmad Jakob Meshal (US1, US2, US3 og US8)
using System.Data.Common; // Fælles databaseklasser for SQL Server og MySQL

namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Henter vagtopgaver fra holdets tabel vagter og kobler bestilling, kunde, tildelinger og rapporter på.
    public class VagtopgaveRepo : IVagtopgaveRepo // Klassen følger interfacet
    { // Start på klassen
        private readonly DBConnecter _db; // Holdets klasse der giver forbindelsen til databasen

        public VagtopgaveRepo(DBConnecter db) // Konstruktør: får DBConnecter fra Program.cs
        { // Start på konstruktøren
            _db = db; // Gemmer forbindelses-klassen
        } // Slut på konstruktøren

        public List<Vagtopgave> HentAlle() // US1
        { // Start på metoden
            return Hent("WHERE v.Arkiveret = 0", null); // Alle opgaver, som ikke er arkiveret (US19)
        } // Slut på metoden

        public List<Vagtopgave> HentArkiverede() // US19: de arkiverede opgaver
        { // Start på metoden
            return Hent("WHERE v.Arkiveret = 1", null); // Kun arkiverede opgaver
        } // Slut på metoden

        public void SaetArkiveret(int vagtId, bool arkiveret) // US19: arkiver eller gendan en vagtopgave
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen
                DbCommand cmd = conn.LavKommando("UPDATE vagter SET Arkiveret = @Arkiveret WHERE VagtId = @VagtId"); // SQL'en
                cmd.Parameters.AddWithValue("@Arkiveret", arkiveret); // true = arkiver, false = gendan
                cmd.Parameters.AddWithValue("@VagtId", vagtId); // Hvilken vagt
                cmd.ExecuteNonQuery(); // Kører SQL'en
            } // Slut på using
        } // Slut på metoden

        public List<Vagtopgave> HentForKunde(int kundeId) // US8
        { // Start på metoden
            return Hent("WHERE b.KundeId = @Vaerdi", kundeId); // Kun opgaver fra kundens egne bestillinger
        } // Slut på metoden

        public Vagtopgave? HentMedId(int vagtId) // US2 og US3
        { // Start på metoden
            return Hent("WHERE v.VagtId = @Vaerdi", vagtId).FirstOrDefault(); // Én opgave eller null
        } // Slut på metoden

        private List<Vagtopgave> Hent(string betingelse, int? vaerdi) // Fælles hjælpemetode for de tre metoder
        { // Start på metoden
            List<Vagtopgave> opgaver = new List<Vagtopgave>(); // Her samles resultatet
            Dictionary<int, Vagtopgave> opgaveEfterId = new Dictionary<int, Vagtopgave>(); // Gør det nemt at finde en opgave ud fra id
            Dictionary<int, Vagtbestilling> bestillingEfterId = new Dictionary<int, Vagtbestilling>(); // Så flere opgaver kan dele samme bestilling

            using (DbConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den igen til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen

                // 1) Opgaverne med bestilling, kunde og bekræftelse
                string sql = $@"SELECT v.VagtId, v.Dato, v.StartTid, v.SlutTid, v.Adresse, v.KundensOpgaveBeskrivelse, -- kolonnerne der hentes
                                       v.Virksomhed, v.LSSbeskrivelse, v.Krav, v.AntalMedarbejder, v.Arkiveret, -- flere kolonner
                                       b.Id AS BestillingId, b.Bestillingsdato, b.Status AS BestillingStatus, b.KundeId, -- flere kolonner
                                       k.Navn AS KundeNavn, k.Email AS KundeEmail, k.Telefonnummer AS KundeTelefon, -- flere kolonner
                                       bk.Id AS BekraeftelseId, bk.AdministratorId AS BekraeftetAf, bk.Afsendelsesdato -- flere kolonner
                                FROM vagter v -- tabellen der hentes fra
                                LEFT JOIN Vagtbestilling b ON b.Id = v.VagtbestillingId -- kobler Vagtbestilling på (kan mangle)
                                LEFT JOIN Bruger k ON k.BrugerId = b.KundeId -- kobler Bruger på (kan mangle)
                                LEFT JOIN Bekraeftelse bk ON bk.VagtbestillingId = b.Id -- kobler Bekraeftelse på (kan mangle)
                                {betingelse} -- evt. betingelse (WHERE) fra metoden
                                ORDER BY v.StartTid"; // SQL'en: LEFT JOIN fordi gamle vagter kan mangle en bestilling
                using (DbCommand cmd = LavKommando(sql, conn, vaerdi)) // Laver kommandoen med evt. værdi
                using (DbDataReader r = cmd.ExecuteReader()) // Kører SQL'en og læser svaret
                { // Start på using
                    while (r.Read()) // Én gang for hver række
                    { // Start på while
                        Vagtopgave opgave = new Vagtopgave // Laver en ny vagtopgave
                        { // Start på objektet
                            Vagt = new Vagt // Holdets vagt-objekt fyldes ud
                            { // Start på vagten
                                VagtId = (int)r["VagtId"], // Vagtens nummer
                                Dato = (DateTime)r["Dato"], // Vagtens dato
                                StartTid = (DateTime)r["StartTid"], // Starttid
                                SlutTid = (DateTime)r["SlutTid"], // Sluttid
                                Adresse = (string)r["Adresse"], // Adresse
                                KundensOpgaveBeskrivelse = (string)r["KundensOpgaveBeskrivelse"], // Kundens beskrivelse
                                Virksomhed = (string)r["Virksomhed"], // Holdets virksomhedsfelt
                                LSSBeskrivelse = (string)r["LSSbeskrivelse"], // LSS' beskrivelse
                                Krav = (string)r["Krav"], // Krav
                                AntalMedarbejder = (int)r["AntalMedarbejder"], // Antal medarbejdere
                                Arkiveret = Convert.ToBoolean(r["Arkiveret"]) // US5/US19: er vagten arkiveret?
                            } // Slut på vagten
                        }; // Slut på objektet

                        if (r["BestillingId"] != DBNull.Value) // Har vagten en bestilling?
                        { // Start på if
                            int bestillingId = (int)r["BestillingId"]; // Bestillingens nummer
                            if (!bestillingEfterId.TryGetValue(bestillingId, out Vagtbestilling? bestilling)) // Har vi ikke set bestillingen før?
                            { // Start på if
                                bestilling = new Vagtbestilling // Laver bestillingen
                                { // Start på objektet
                                    Id = bestillingId, // Nummer
                                    Bestillingsdato = (DateTime)r["Bestillingsdato"], // Hvornår den blev bestilt
                                    Status = (string)r["BestillingStatus"], // Status
                                    KundeId = (int)r["KundeId"], // Kundens nummer
                                    Kunde = new Kunde // Kunden bag bestillingen
                                    { // Start på kunden
                                        Bruger = new Bruger // Holdets bruger-objekt
                                        { // Start på brugeren
                                            BrugerId = (int)r["KundeId"], // Kundens nummer
                                            Navn = (string)r["KundeNavn"], // Virksomhedens navn
                                            Email = (string)r["KundeEmail"], // Email
                                            Telefonnummer = (string)r["KundeTelefon"], // Telefon
                                            ErKunde = true // Det er en kunde
                                        } // Slut på brugeren
                                    } // Slut på kunden
                                }; // Slut på objektet
                                if (r["BekraeftelseId"] != DBNull.Value) // Findes der en bekræftelse?
                                { // Start på if
                                    bestilling.Bekræftelse = new Bekræftelse // Laver bekræftelsen
                                    { // Start på objektet
                                        Id = (int)r["BekraeftelseId"], // Nummer
                                        VagtbestillingId = bestillingId, // Hvilken bestilling
                                        AdministratorId = (int)r["BekraeftetAf"], // Hvem der sendte den
                                        Afsendelsesdato = r["Afsendelsesdato"] == DBNull.Value ? null : (DateTime)r["Afsendelsesdato"] // Tom hvis ikke sendt
                                    }; // Slut på objektet
                                } // Slut på if
                                bestillingEfterId.Add(bestillingId, bestilling); // Husker bestillingen til næste række
                            } // Slut på if
                            bestilling.TilføjOpgave(opgave); // Opgaven lægges i bestillingen (metode fra diagrammet)
                        } // Slut på if

                        opgaver.Add(opgave); // Opgaven lægges i resultatet
                        opgaveEfterId.Add(opgave.Id, opgave); // Og i ordbogen
                    } // Slut på while
                } // Slut på using

                if (opgaver.Count == 0) // Ingen opgaver fundet?
                { // Start på if
                    return opgaver; // Så er der intet mere at hente
                } // Slut på if

                // 2) Tildelingerne (holdets tabel Tilmelding) med medarbejderens oplysninger
                sql = $@"SELECT t.Id, t.VagtId, t.BrugerId, t.Tildelingsdato, t.Status, t.AdministratorId, -- kolonnerne der hentes
                                m.Navn, m.Email, m.Telefonnummer -- flere kolonner
                         FROM Tilmelding t -- tabellen der hentes fra
                         JOIN Bruger m ON m.BrugerId = t.BrugerId -- kobler Bruger på
                         JOIN vagter v ON v.VagtId = t.VagtId -- kobler vagter på
                         LEFT JOIN Vagtbestilling b ON b.Id = v.VagtbestillingId -- kobler Vagtbestilling på (kan mangle)
                         {betingelse} -- evt. betingelse (WHERE) fra metoden
                         ORDER BY m.Navn"; // Samme betingelse som før, så vi kun henter det vi skal bruge
                using (DbCommand cmd = LavKommando(sql, conn, vaerdi)) // Laver kommandoen
                using (DbDataReader r = cmd.ExecuteReader()) // Kører SQL'en
                { // Start på using
                    while (r.Read()) // Én gang for hver tildeling
                    { // Start på while
                        Vagtopgave opgave = opgaveEfterId[(int)r["VagtId"]]; // Finder opgaven tildelingen hører til
                        opgave.Tildelinger.Add(new Vagttildeling // Lægger tildelingen på opgaven
                        { // Start på objektet
                            Id = (int)r["Id"], // Tildelingens nummer
                            VagtopgaveId = opgave.Id, // Hvilken opgave
                            Vagtopgave = opgave, // Selve opgaven
                            MedarbejderId = (int)r["BrugerId"], // Hvilken medarbejder
                            Medarbejder = new Medarbejder // Medarbejderen
                            { // Start på medarbejderen
                                Bruger = new Bruger // Holdets bruger-objekt
                                { // Start på brugeren
                                    BrugerId = (int)r["BrugerId"], // Nummer
                                    Navn = (string)r["Navn"], // Navn
                                    Email = (string)r["Email"], // Email
                                    Telefonnummer = (string)r["Telefonnummer"], // Telefon
                                    ErMedarbejder = true // Det er en medarbejder
                                } // Slut på brugeren
                            }, // Slut på medarbejderen
                            Tildelingsdato = (DateTime)r["Tildelingsdato"], // Hvornår
                            Status = (string)r["Status"], // Status
                            AdministratorId = r["AdministratorId"] == DBNull.Value ? null : (int)r["AdministratorId"] // Kan mangle i holdets gamle rækker
                        }); // Slut på objektet
                    } // Slut på while
                } // Slut på using

                // 3) Rapporterne (holdets tabel vagtRapport) med navnet på den der skrev dem
                sql = $@"SELECT r.VagtRapportId, r.vagtId, r.BrugerId, r.Rapport, r.OprettetTidspunkt, r.GodkendtAfAdmin, m.Navn AS SkrevetAf -- kolonnerne der hentes (GodkendtAfAdmin til US8)
                         FROM vagtRapport r -- tabellen der hentes fra
                         JOIN Bruger m ON m.BrugerId = r.BrugerId -- kobler Bruger på
                         JOIN vagter v ON v.VagtId = r.vagtId -- kobler vagter på
                         LEFT JOIN Vagtbestilling b ON b.Id = v.VagtbestillingId -- kobler Vagtbestilling på (kan mangle)
                         {betingelse} -- evt. betingelse (WHERE) fra metoden
                         ORDER BY r.OprettetTidspunkt"; // Samme betingelse igen
                using (DbCommand cmd = LavKommando(sql, conn, vaerdi)) // Laver kommandoen
                using (DbDataReader r = cmd.ExecuteReader()) // Kører SQL'en
                { // Start på using
                    while (r.Read()) // Én gang for hver rapport
                    { // Start på while
                        Vagtopgave opgave = opgaveEfterId[(int)r["vagtId"]]; // Finder opgaven rapporten hører til
                        opgave.Rapporter.Add(new Rapportvisning // Lægger rapporten på opgaven
                        { // Start på objektet
                            VagtRapport = new VagtRapport // Holdets rapport-objekt
                            { // Start på rapporten
                                VagtRapportId = (int)r["VagtRapportId"], // Nummer
                                VagtId = opgave.Id, // Hvilken vagt
                                BrugerId = (int)r["BrugerId"], // Hvem der skrev den
                                Rapport = (string)r["Rapport"] // Teksten
                            }, // Slut på rapporten
                            OprettetTidspunkt = (DateTime)r["OprettetTidspunkt"], // Hvornår den blev skrevet
                            SkrevetAf = (string)r["SkrevetAf"], // Medarbejderens navn
                            ErGodkendt = r["GodkendtAfAdmin"] != DBNull.Value, // US8: godkendt hvis der står et tidspunkt
                            Vagtopgave = opgave // Opgaven den handler om
                        }); // Slut på objektet
                    } // Slut på while
                } // Slut på using
            } // Slut på using (forbindelsen lukkes her)

            return opgaver; // Sender listen tilbage
        } // Slut på metoden

        private static DbCommand LavKommando(string sql, DbConnection conn, int? vaerdi) // Hjælpemetode der laver en SQL-kommando
        { // Start på metoden
            DbCommand cmd = conn.LavKommando(sql); // Ny kommando på forbindelsen
            if (vaerdi != null) // Er der en værdi til betingelsen?
            { // Start på if
                cmd.Parameters.AddWithValue("@Vaerdi", vaerdi.Value); // Sættes ind som parameter (beskytter mod SQL-injection)
            } // Slut på if
            return cmd; // Sender kommandoen tilbage
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
