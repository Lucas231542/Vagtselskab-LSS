// Udviklet af Ahmad Jakob Meshal (US2 og US3)
using System.Data.Common; // Fælles databaseklasser for SQL Server og MySQL

namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Gemmer og fjerner tildelinger i holdets tabel Tilmelding.
    // Holdets egen side "Mine vagter" (US7) læser samme tabel, så den viser altid det rigtige.
    public class VagttildelingRepo : IVagttildelingRepo // Klassen følger interfacet
    { // Start på klassen
        private readonly DBConnecter _db; // Holdets klasse der giver forbindelsen til databasen

        public VagttildelingRepo(DBConnecter db) // Konstruktør: får DBConnecter fra Program.cs
        { // Start på konstruktøren
            _db = db; // Gemmer forbindelses-klassen
        } // Slut på konstruktøren

        public void Opret(Vagttildeling tildeling) // US2: "systemet kobler medarbejderen til vagten"
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen
                string sql = @"INSERT INTO Tilmelding (VagtId, BrugerId, Tildelingsdato, Status, AdministratorId) -- tabellen og kolonnerne der udfyldes
                               VALUES (@VagtId, @BrugerId, @Tildelingsdato, @Status, @AdministratorId); " + conn.HentNytId(); // Indsætter rækken og giver det nye id tilbage
                using (DbCommand cmd = conn.LavKommando(sql)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@VagtId", tildeling.VagtopgaveId); // Hvilken vagt
                    cmd.Parameters.AddWithValue("@BrugerId", tildeling.MedarbejderId); // Hvilken medarbejder
                    cmd.Parameters.AddWithValue("@Tildelingsdato", tildeling.Tildelingsdato); // Hvornår
                    cmd.Parameters.AddWithValue("@Status", tildeling.Status); // Status
                    cmd.Parameters.AddWithValue("@AdministratorId", (object?)tildeling.AdministratorId ?? DBNull.Value); // Administratoren (eller NULL)
                    tildeling.Id = Convert.ToInt32(cmd.ExecuteScalar()); // Kører SQL'en og gemmer det nye id
                } // Slut på using
            } // Slut på using
        } // Slut på metoden

        public bool Fjern(int tildelingId) // US3: "systemet fjerner medarbejderen fra vagten"
        { // Start på metoden
            using (DbConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen
                string sql = "DELETE FROM Tilmelding WHERE Id = @Id"; // Sletter netop denne tildeling
                using (DbCommand cmd = conn.LavKommando(sql)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Id", tildelingId); // Hvilken tildeling
                    return cmd.ExecuteNonQuery() > 0; // Sand hvis en række blev slettet
                } // Slut på using
            } // Slut på using
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
