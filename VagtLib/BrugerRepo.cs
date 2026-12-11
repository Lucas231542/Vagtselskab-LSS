using System.Data.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace VagtLib
{
    public class BrugerRepo : IBrugerRepo
    {
        private readonly DBConnecter _db = new DBConnecter();


        public Bruger LavBruger(DbDataReader r)
        // Hjælpemetode: Laver en række fra databasen om til et bruger-objekt
        // Skrives en gang bruges 3 steder (GetAll, GetById, Login) Undgå at gentage kode
        {
            return new Bruger
            {
                BrugerId = r.GetInt32(0),
                Navn = r.GetString(1),
                Email = r.GetString(2),
                Brugernavn = r.GetString(3),
                Adgangskode = r.GetString(4),
                Telefonnummer = r.GetString(5),
                ErLeder = r.GetBoolean(6),
                ErMedarbejder = r.GetBoolean(7),
                ErKunde = r.GetBoolean(8)
            };
        }

        // Read: hent alle brugere
        public List<Bruger> GetAll()
        {
            List<Bruger> brugere = new List<Bruger>();

            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "SELECT BrugerId, Navn, Email, Brugernavn, Adgangskode, Telefonnummer, ErLeder, ErMedarbejder, ErKunde FROM Bruger";
                DbCommand cmd = conn.LavKommando(sql);
                DbDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    brugere.Add(LavBruger(r));
                }
            }

            return brugere;
        }


        // Read: Hent en bruger ud fra id 
        public Bruger? GetById(int brugerId)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql =
                    "SELECT BrugerId, Navn, Email, Brugernavn, Adgangskode, Telefonnummer, ErLeder, ErMedarbejder, ErKunde FROM Bruger WHERE  BrugerId = @brugerId";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@BrugerId", brugerId);
                DbDataReader r = cmd.ExecuteReader();

                if (r.Read())
                {
                    return LavBruger(r);
                }
            }

            return null;
        }

        // Read: Tjek brugernavn og adgangskode ved Login
        public Bruger? Login(string brugernavn, string adgangskode)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql =
                    "SELECT BrugerId, Navn, Email, Brugernavn, Adgangskode, Telefonnummer, ErLeder, ErMedarbejder, ErKunde FROM Bruger WHERE Brugernavn = @Brugernavn AND Adgangskode = @Adgangskode ";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@Brugernavn", brugernavn);
                cmd.Parameters.AddWithValue("@Adgangskode", adgangskode);
                DbDataReader r = cmd.ExecuteReader();

                if (r.Read())
                {
                    return LavBruger(r);
                }
            }

            return null;
        }


        // Create: Opret en ny bruger 

        public void Opret(Bruger bruger)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = " INSERT INTO Bruger (Navn, Email, Brugernavn, Adgangskode, Telefonnummer, ErLeder, ErMedarbejder, ErKunde)" +
                             "VALUES (@Navn, @Email, @Brugernavn, @Adgangskode, @Telefonnummer, @ErLeder, @ErMedarbejder, @ErKunde)";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@Navn", bruger.Navn);
                cmd.Parameters.AddWithValue("@Email", bruger.Email);
                cmd.Parameters.AddWithValue("@Brugernavn", bruger.Brugernavn);
                cmd.Parameters.AddWithValue("@Adgangskode", bruger.Adgangskode);
                cmd.Parameters.AddWithValue("@Telefonnummer", bruger.Telefonnummer);
                cmd.Parameters.AddWithValue("@ErLeder", bruger.ErLeder);
                cmd.Parameters.AddWithValue("@ErMedarbejder", bruger.ErMedarbejder);
                cmd.Parameters.AddWithValue("@ErKunde", bruger.ErKunde);
                cmd.ExecuteNonQuery();
            }
        }

        // Update: ret en eksisterende bruger

        public void Update(Bruger bruger)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Bruger SET Navn = @Navn, Email = @Email, Brugernavn = @Brugernavn," +
                             "Adgangskode = @Adgangskode, Telefonnummer = @Telefonnummer, ErLeder = @ErLeder, ErMedarbejder = @ErMedarbejder, ErKunde = @ErKunde " +
                             "WHERE BrugerId = @BrugerId";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@Navn", bruger.Navn);
                cmd.Parameters.AddWithValue("@Email", bruger.Email);
                cmd.Parameters.AddWithValue("@Brugernavn", bruger.Brugernavn);
                cmd.Parameters.AddWithValue("@Adgangskode", bruger.Adgangskode);
                cmd.Parameters.AddWithValue("@Telefonnummer", bruger.Telefonnummer);
                cmd.Parameters.AddWithValue("@ErLeder", bruger.ErLeder);
                cmd.Parameters.AddWithValue("@ErMedarbejder", bruger.ErMedarbejder);
                cmd.Parameters.AddWithValue("@ErKunde", bruger.ErKunde);
                cmd.Parameters.AddWithValue("@BrugerId", bruger.BrugerId);
                cmd.ExecuteNonQuery();
            }
        }

        // Delete: Slet en bruger ud fra id
        public void Delete(int brugerId)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Bruger WHERE BrugerId = @BrugerId";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@BrugerId", brugerId);
                cmd.ExecuteNonQuery();
            }
        }


    }
}
