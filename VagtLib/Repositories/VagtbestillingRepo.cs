// Udviklet af Ahmad Jakob Meshal
// US21 (Admin skal bekræfte bestilling): Som administrator vil jeg kunne se og bekræfte nye bestillinger fra kunder,
// så det kun er godkendte bestillinger, der bliver til vagtopgaver.
using System.Data.Common; // DbConnection, DbCommand og DbDataReader

namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    public class VagtbestillingRepo : IVagtbestillingRepo // Repo der arbejder med tabellen Vagtbestilling
    { // Start på klassen
        private DBConnecter _db; // Holdets klasse der giver en forbindelse til databasen

        public VagtbestillingRepo(DBConnecter db) // Konstruktør, DBConnecter kommer fra Program.cs
        { // Start på konstruktøren
            _db = db; // Gemmer forbindelses-klassen
        } // Slut på konstruktøren

        public List<Vagtbestilling> HentAfventende() // Henter alle bestillinger der venter på at blive bekræftet
        { // Start på metoden
            List<Vagtbestilling> bestillinger = new List<Vagtbestilling>(); // Listen der bliver sendt tilbage

            using (DbConnection conn = _db.GetConnection()) // Åbner en forbindelse til databasen
            { // Start på using
                conn.Open(); // Forbinder

                string sql = "SELECT b.Id, b.Bestillingsdato, b.Status, b.KundeId, k.Navn, k.Telefonnummer, " + // Bestilling og kunde
                             "v.VagtId, v.StartTid, v.SlutTid, v.Adresse, v.KundensOpgaveBeskrivelse, v.AntalMedarbejder " + // Vagterne i bestillingen
                             "FROM Vagtbestilling b " + // Fra tabellen med bestillinger
                             "JOIN Bruger k ON k.BrugerId = b.KundeId " + // Kunden der har bestilt
                             "LEFT JOIN vagter v ON v.VagtbestillingId = b.Id " + // Vagterne (kan mangle)
                             "WHERE b.Status = @Status " + // Kun dem der afventer
                             "ORDER BY b.Bestillingsdato, b.Id, v.StartTid"; // Ældste bestilling først

                using (DbCommand cmd = conn.LavKommando(sql)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Status", Vagtbestilling.StatusAfventer); // Status = Afventer

                    using (DbDataReader reader = cmd.ExecuteReader()) // Kører SQL'en
                    { // Start på using
                        while (reader.Read()) // Én række ad gangen
                        { // Start på løkken
                            int bestillingId = reader.GetInt32(0); // Bestillingens nummer

                            Vagtbestilling? bestilling = null; // Bestillingen rækken hører til
                            foreach (Vagtbestilling b in bestillinger) // Kig efter om vi allerede har bestillingen
                            { // Start på løkken
                                if (b.Id == bestillingId) // Har vi den?
                                { // Start på if
                                    bestilling = b; // Så bruger vi den
                                } // Slut på if
                            } // Slut på løkken

                            if (bestilling == null) // Hvis det er en ny bestilling
                            { // Start på if
                                bestilling = new Vagtbestilling(); // Lav en ny bestilling
                                bestilling.Id = bestillingId; // Sæt nummer
                                bestilling.Bestillingsdato = reader.GetDateTime(1); // Sæt dato
                                bestilling.Status = reader.GetString(2); // Sæt status
                                bestilling.KundeId = reader.GetInt32(3); // Sæt kundens nummer
                                bestilling.Kunde = new Kunde(); // Lav kunden
                                bestilling.Kunde.Bruger.BrugerId = reader.GetInt32(3); // Kundens nummer
                                bestilling.Kunde.Bruger.Navn = reader.GetString(4); // Virksomhedens navn
                                bestilling.Kunde.Bruger.Telefonnummer = reader.GetString(5); // Kundens telefon
                                bestillinger.Add(bestilling); // Læg bestillingen i listen
                            } // Slut på if

                            if (reader.IsDBNull(6) == false) // Hvis rækken har en vagt
                            { // Start på if
                                Vagtopgave opgave = new Vagtopgave(); // Lav en ny vagtopgave
                                opgave.Vagt.VagtId = reader.GetInt32(6); // Vagtens nummer
                                opgave.Vagt.StartTid = reader.GetDateTime(7); // Starttid
                                opgave.Vagt.SlutTid = reader.GetDateTime(8); // Sluttid
                                opgave.Vagt.Adresse = reader.GetString(9); // Adresse
                                opgave.Vagt.KundensOpgaveBeskrivelse = reader.GetString(10); // Hvad kunden vil have
                                opgave.Vagt.AntalMedarbejder = reader.GetInt32(11); // Antal medarbejdere
                                bestilling.TilføjOpgave(opgave); // Læg vagten på bestillingen
                            } // Slut på if
                        } // Slut på løkken
                    } // Slut på using
                } // Slut på using
            } // Slut på using

            return bestillinger; // Send listen tilbage
        } // Slut på metoden

        public bool Bekraeft(int bestillingId, int administratorId) // Bekræfter en bestilling
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner en forbindelse til databasen
            { // Start på using
                conn.Open(); // Forbinder

                string sqlStatus = "UPDATE Vagtbestilling SET Status = @NyStatus WHERE Id = @Id AND Status = @GammelStatus"; // Kun hvis den stadig afventer
                int antal = 0; // Hvor mange rækker der blev ændret
                using (DbCommand cmd = conn.LavKommando(sqlStatus)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@NyStatus", Vagtbestilling.StatusBekræftet); // Ny status = Bekræftet
                    cmd.Parameters.AddWithValue("@Id", bestillingId); // Hvilken bestilling
                    cmd.Parameters.AddWithValue("@GammelStatus", Vagtbestilling.StatusAfventer); // Den skal afvente nu
                    antal = cmd.ExecuteNonQuery(); // Kører SQL'en
                } // Slut på using

                if (antal == 0) // Hvis bestillingen ikke afventede (eller ikke findes)
                { // Start på if
                    return false; // Så sker der ikke mere
                } // Slut på if

                string sqlTael = "SELECT COUNT(*) FROM Bekraeftelse WHERE VagtbestillingId = @Id"; // Findes der allerede en bekræftelse?
                int findes = 0; // Antal bekræftelser
                using (DbCommand cmd = conn.LavKommando(sqlTael)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Id", bestillingId); // Hvilken bestilling
                    findes = Convert.ToInt32(cmd.ExecuteScalar()); // Kører SQL'en og læser tallet
                } // Slut på using

                string sqlBekraeft = ""; // SQL'en der gemmer bekræftelsen
                if (findes == 0) // Hvis der ikke er en bekræftelse endnu
                { // Start på if
                    sqlBekraeft = "INSERT INTO Bekraeftelse (VagtbestillingId, AdministratorId, Afsendelsesdato) VALUES (@Id, @AdminId, @Nu)"; // Lav en ny
                } // Slut på if
                else // Hvis der allerede er en (som ikke er sendt)
                { // Start på else
                    sqlBekraeft = "UPDATE Bekraeftelse SET AdministratorId = @AdminId, Afsendelsesdato = @Nu WHERE VagtbestillingId = @Id"; // Opdater den
                } // Slut på else

                using (DbCommand cmd = conn.LavKommando(sqlBekraeft)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Id", bestillingId); // Hvilken bestilling
                    cmd.Parameters.AddWithValue("@AdminId", administratorId); // Hvilken administrator
                    cmd.Parameters.AddWithValue("@Nu", DateTime.Now); // Tidspunktet lige nu
                    cmd.ExecuteNonQuery(); // Kører SQL'en
                } // Slut på using
            } // Slut på using

            return true; // Bestillingen er bekræftet
        } // Slut på metoden

        public bool Afvis(int bestillingId) // Afviser en bestilling
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner en forbindelse til databasen
            { // Start på using
                conn.Open(); // Forbinder

                string sql = "UPDATE Vagtbestilling SET Status = @NyStatus WHERE Id = @Id AND Status = @GammelStatus"; // Kun hvis den stadig afventer
                using (DbCommand cmd = conn.LavKommando(sql)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@NyStatus", Vagtbestilling.StatusAnnulleret); // Ny status = Annulleret
                    cmd.Parameters.AddWithValue("@Id", bestillingId); // Hvilken bestilling
                    cmd.Parameters.AddWithValue("@GammelStatus", Vagtbestilling.StatusAfventer); // Den skal afvente nu
                    int antal = cmd.ExecuteNonQuery(); // Kører SQL'en
                    return antal > 0; // Sand hvis bestillingen blev afvist
                } // Slut på using
            } // Slut på using
        } // Slut på metoden

        // Udviklet af Ahmad Jakob Meshal
        // US4 (Opret vagtopgave som kunde): kunden laver en bestilling med én vagt, som LSS skal bekræfte.
        public int OpretForKunde(int kundeId, Vagt vagt) // Laver bestillingen og vagten
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner en forbindelse til databasen
            { // Start på using
                conn.Open(); // Forbinder

                string sqlBestilling = "INSERT INTO Vagtbestilling (KundeId, Bestillingsdato, Status) VALUES (@KundeId, @Nu, @Status)"; // Ny bestilling
                using (DbCommand cmd = conn.LavKommando(sqlBestilling)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@KundeId", kundeId); // Hvilken kunde
                    cmd.Parameters.AddWithValue("@Nu", DateTime.Now); // Tidspunktet lige nu
                    cmd.Parameters.AddWithValue("@Status", Vagtbestilling.StatusAfventer); // Den skal bekræftes af LSS
                    cmd.ExecuteNonQuery(); // Kører SQL'en
                } // Slut på using

                int bestillingId = 0; // Nummeret på den nye bestilling
                string sqlNummer = "SELECT MAX(Id) FROM Vagtbestilling WHERE KundeId = @KundeId"; // Kundens nyeste bestilling
                using (DbCommand cmd = conn.LavKommando(sqlNummer)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@KundeId", kundeId); // Hvilken kunde
                    bestillingId = Convert.ToInt32(cmd.ExecuteScalar()); // Læser nummeret
                } // Slut på using

                string sqlVagt = "INSERT INTO vagter (Dato, StartTid, SlutTid, Adresse, KundensOpgaveBeskrivelse, Virksomhed, LSSbeskrivelse, Krav, AntalMedarbejder, VagtbestillingId) " + // Kolonnerne
                                 "VALUES (@Dato, @StartTid, @SlutTid, @Adresse, @Beskrivelse, @Virksomhed, @LSS, @Krav, @Antal, @BestillingId)"; // Værdierne
                using (DbCommand cmd = conn.LavKommando(sqlVagt)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Dato", vagt.StartTid.Date); // Dagen for vagten
                    cmd.Parameters.AddWithValue("@StartTid", vagt.StartTid); // Starttid
                    cmd.Parameters.AddWithValue("@SlutTid", vagt.SlutTid); // Sluttid
                    cmd.Parameters.AddWithValue("@Adresse", vagt.Adresse); // Adresse
                    cmd.Parameters.AddWithValue("@Beskrivelse", vagt.KundensOpgaveBeskrivelse); // Kundens beskrivelse
                    cmd.Parameters.AddWithValue("@Virksomhed", vagt.Virksomhed); // Kundens navn
                    cmd.Parameters.AddWithValue("@LSS", vagt.LSSBeskrivelse ?? ""); // LSS' beskrivelse (tom når kunden bestiller, US18: udfyldt når admin opretter)
                    cmd.Parameters.AddWithValue("@Krav", vagt.Krav); // Kundens krav
                    cmd.Parameters.AddWithValue("@Antal", vagt.AntalMedarbejder); // Antal medarbejdere
                    cmd.Parameters.AddWithValue("@BestillingId", bestillingId); // Kobler vagten til bestillingen
                    cmd.ExecuteNonQuery(); // Kører SQL'en
                } // Slut på using

                return bestillingId; // Sender bestillingens nummer tilbage
            } // Slut på using
        } // Slut på metoden

        // Udviklet af Ahmad Jakob Meshal
        // US5 (Slet/arkiver vagtopgave som kunde): bestillingen bliver annulleret, og vagten bliver arkiveret (ikke slettet).
        public bool Annuller(int bestillingId) // Annullerer en bestilling, der stadig afventer
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner en forbindelse til databasen
            { // Start på using
                conn.Open(); // Forbinder

                int antal = 0; // Hvor mange rækker der blev ændret
                string sqlStatus = "UPDATE Vagtbestilling SET Status = @NyStatus WHERE Id = @Id AND Status = @GammelStatus"; // Kun hvis den stadig afventer
                using (DbCommand cmd = conn.LavKommando(sqlStatus)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@NyStatus", Vagtbestilling.StatusAnnulleret); // Ny status = Annulleret
                    cmd.Parameters.AddWithValue("@Id", bestillingId); // Hvilken bestilling
                    cmd.Parameters.AddWithValue("@GammelStatus", Vagtbestilling.StatusAfventer); // Den skal afvente nu
                    antal = cmd.ExecuteNonQuery(); // Kører SQL'en
                } // Slut på using

                if (antal == 0) // Hvis bestillingen ikke afventede
                { // Start på if
                    return false; // Så sker der ikke mere
                } // Slut på if

                string sqlArkiver = "UPDATE vagter SET Arkiveret = 1 WHERE VagtbestillingId = @Id"; // Arkiverer vagterne i bestillingen
                using (DbCommand cmd = conn.LavKommando(sqlArkiver)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Id", bestillingId); // Hvilken bestilling
                    cmd.ExecuteNonQuery(); // Kører SQL'en
                } // Slut på using
            } // Slut på using

            return true; // Bestillingen er annulleret
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
