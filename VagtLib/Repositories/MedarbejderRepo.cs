// Udviklet af Ahmad Jakob Meshal (US2 og US3)
using Microsoft.Data.SqlClient; // Samme databasebibliotek som holdet bruger

namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Henter medarbejdere fra holdets tabel Bruger (ErMedarbejder = 1) med tildelinger og fravær.
    public class MedarbejderRepo : IMedarbejderRepo // Klassen følger interfacet
    { // Start på klassen
        private readonly DBConnecter _db; // Holdets klasse der giver forbindelsen til databasen

        public MedarbejderRepo(DBConnecter db) // Konstruktør: får DBConnecter fra Program.cs
        { // Start på konstruktøren
            _db = db; // Gemmer forbindelses-klassen
        } // Slut på konstruktøren

        public List<Medarbejder> HentAlle() // Alle medarbejdere
        { // Start på metoden
            return Hent(null); // null = ingen filter
        } // Slut på metoden

        public Medarbejder? HentMedId(int medarbejderId) // Én medarbejder
        { // Start på metoden
            return Hent(medarbejderId).FirstOrDefault(); // Den første (og eneste) eller null
        } // Slut på metoden

        private List<Medarbejder> Hent(int? id) // Fælles hjælpemetode
        { // Start på metoden
            Dictionary<int, Medarbejder> medarbejdere = new Dictionary<int, Medarbejder>(); // Medarbejderne efter id
            string filter = id == null ? "" : "AND m.BrugerId = @Id"; // Ekstra betingelse hvis vi kun skal have én

            using (SqlConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen

                // 1) Medarbejderne
                string sql = $"SELECT m.BrugerId, m.Navn, m.Email, m.Brugernavn, m.Telefonnummer FROM Bruger m WHERE m.ErMedarbejder = 1 {filter} ORDER BY m.Navn"; // Kun brugere der er medarbejdere
                using (SqlCommand cmd = LavKommando(sql, conn, id)) // Laver kommandoen
                using (SqlDataReader r = cmd.ExecuteReader()) // Kører SQL'en
                { // Start på using
                    while (r.Read()) // Én gang for hver medarbejder
                    { // Start på while
                        Medarbejder m = new Medarbejder // Ny medarbejder
                        { // Start på objektet
                            Bruger = new Bruger // Holdets bruger-objekt
                            { // Start på brugeren
                                BrugerId = (int)r["BrugerId"], // Nummer
                                Navn = (string)r["Navn"], // Navn
                                Email = (string)r["Email"], // Email
                                Brugernavn = (string)r["Brugernavn"], // Brugernavn
                                Telefonnummer = (string)r["Telefonnummer"], // Telefon
                                ErMedarbejder = true // Det er en medarbejder
                            } // Slut på brugeren
                        }; // Slut på objektet
                        medarbejdere.Add(m.Id, m); // Gemmes i ordbogen
                    } // Slut på while
                } // Slut på using

                // 2) De aktive tildelinger med vagtens tidsrum (bruges af ErLedig)
                sql = $@"SELECT t.Id, t.VagtId, t.BrugerId, t.Tildelingsdato, t.Status, t.AdministratorId, v.StartTid, v.SlutTid -- kolonnerne der hentes
                         FROM Tilmelding t -- tabellen der hentes fra
                         JOIN vagter v ON v.VagtId = t.VagtId -- kobler vagter på
                         JOIN Bruger m ON m.BrugerId = t.BrugerId -- kobler Bruger på
                         WHERE t.Status = 'Aktiv' AND m.ErMedarbejder = 1 {filter}"; // Kun aktive tildelinger
                using (SqlCommand cmd = LavKommando(sql, conn, id)) // Laver kommandoen
                using (SqlDataReader r = cmd.ExecuteReader()) // Kører SQL'en
                { // Start på using
                    while (r.Read()) // Én gang for hver tildeling
                    { // Start på while
                        Medarbejder m = FindMedarbejder(medarbejdere, (int)r["BrugerId"]); // Finder medarbejderen
                        m.Tildelinger.Add(new Vagttildeling // Lægger tildelingen på medarbejderen
                        { // Start på objektet
                            Id = (int)r["Id"], // Nummer
                            VagtopgaveId = (int)r["VagtId"], // Hvilken opgave
                            Vagtopgave = new Vagtopgave { Vagt = new Vagt { VagtId = (int)r["VagtId"], StartTid = (DateTime)r["StartTid"], SlutTid = (DateTime)r["SlutTid"] } }, // Kun opgavens tidsrum
                            MedarbejderId = m.Id, // Hvilken medarbejder
                            Medarbejder = m, // Selve medarbejderen
                            Tildelingsdato = (DateTime)r["Tildelingsdato"], // Hvornår
                            Status = (string)r["Status"], // Status
                            AdministratorId = r["AdministratorId"] == DBNull.Value ? null : (int)r["AdministratorId"] // Kan mangle
                        }); // Slut på objektet
                    } // Slut på while
                } // Slut på using

                // 3) Fravær (fridage og ferie)
                sql = $"SELECT f.Id, f.MedarbejderId, f.Type, f.Startdato, f.Slutdato, f.Status FROM Fravaer f JOIN Bruger m ON m.BrugerId = f.MedarbejderId WHERE m.ErMedarbejder = 1 {filter}"; // Fravær for medarbejdere (evt. kun én)
                using (SqlCommand cmd = LavKommando(sql, conn, id)) // Laver kommandoen
                using (SqlDataReader r = cmd.ExecuteReader()) // Kører SQL'en
                { // Start på using
                    while (r.Read()) // Én gang for hvert fravær
                    { // Start på while
                        Medarbejder m = FindMedarbejder(medarbejdere, (int)r["MedarbejderId"]); // Finder medarbejderen
                        m.Fravær.Add(new Fravær // Lægger fraværet på medarbejderen
                        { // Start på objektet
                            Id = (int)r["Id"], // Nummer
                            MedarbejderId = m.Id, // Hvilken medarbejder
                            Type = (string)r["Type"], // Fridag eller Ferie
                            Startdato = DateOnly.FromDateTime((DateTime)r["Startdato"]), // Første dag
                            Slutdato = DateOnly.FromDateTime((DateTime)r["Slutdato"]), // Sidste dag
                            Status = (string)r["Status"] // Status
                        }); // Slut på objektet
                    } // Slut på while
                } // Slut på using
            } // Slut på using (forbindelsen lukkes her)

            return medarbejdere.Values.ToList(); // Sender listen tilbage
        } // Slut på metoden

        private static Medarbejder FindMedarbejder(Dictionary<int, Medarbejder> liste, int id) // Finder en medarbejder i ordbogen
        { // Start på metoden
            return liste[id]; // Slår op på id
        } // Slut på metoden

        private static SqlCommand LavKommando(string sql, SqlConnection conn, int? id) // Hjælpemetode der laver en kommando
        { // Start på metoden
            SqlCommand cmd = new SqlCommand(sql, conn); // Ny kommando
            if (id != null) // Skal der filtreres på én medarbejder?
            { // Start på if
                cmd.Parameters.AddWithValue("@Id", id.Value); // Id'et sættes ind som parameter
            } // Slut på if
            return cmd; // Sender kommandoen tilbage
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
