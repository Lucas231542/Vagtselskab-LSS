// Udviklet af Ahmad Jakob Meshal (US2 og US3)
using Microsoft.Data.SqlClient; // Samme databasebibliotek som holdet bruger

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
            using (SqlConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen
                string sql = @"INSERT INTO Tilmelding (VagtId, BrugerId, Tildelingsdato, Status, AdministratorId) -- tabellen og kolonnerne der udfyldes
                               OUTPUT INSERTED.Id -- giver det nye id tilbage
                               VALUES (@VagtId, @BrugerId, @Tildelingsdato, @Status, @AdministratorId)"; // Indsætter rækken og giver det nye id tilbage
                using (SqlCommand cmd = new SqlCommand(sql, conn)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@VagtId", tildeling.VagtopgaveId); // Hvilken vagt
                    cmd.Parameters.AddWithValue("@BrugerId", tildeling.MedarbejderId); // Hvilken medarbejder
                    cmd.Parameters.AddWithValue("@Tildelingsdato", tildeling.Tildelingsdato); // Hvornår
                    cmd.Parameters.AddWithValue("@Status", tildeling.Status); // Status
                    cmd.Parameters.AddWithValue("@AdministratorId", (object?)tildeling.AdministratorId ?? DBNull.Value); // Administratoren (eller NULL)
                    tildeling.Id = (int)cmd.ExecuteScalar(); // Kører SQL'en og gemmer det nye id
                } // Slut på using
            } // Slut på using
        } // Slut på metoden

        public bool Fjern(int tildelingId) // US3: "systemet fjerner medarbejderen fra vagten"
        { // Start på metoden
            using (SqlConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            { // Start på using
                conn.Open(); // Forbinder til databasen
                string sql = "DELETE FROM Tilmelding WHERE Id = @Id"; // Sletter netop denne tildeling
                using (SqlCommand cmd = new SqlCommand(sql, conn)) // Laver kommandoen
                { // Start på using
                    cmd.Parameters.AddWithValue("@Id", tildelingId); // Hvilken tildeling
                    return cmd.ExecuteNonQuery() > 0; // Sand hvis en række blev slettet
                } // Slut på using
            } // Slut på using
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
