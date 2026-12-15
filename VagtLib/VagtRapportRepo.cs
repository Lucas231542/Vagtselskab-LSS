using System.Data.Common;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace VagtLib
{
    public class VagtRapportRepo : IVagtRapportRepo
    {
        private readonly DBConnecter _db = new DBConnecter();

        public List<VagtRapport> GetAllVagtRapport()
        {
            List<VagtRapport> vagtRapporter = new List<VagtRapport>();
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM VagtRapport";
                DbCommand cmd = conn.LavKommando(sql);
                DbDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    VagtRapport vagtRapport = new VagtRapport
                    {
                        VagtRapportId = reader.GetInt32(0),
                        VagtId = reader.GetInt32(1),
                        BrugerId = reader.GetInt32(2),
                        Rapport = reader.GetString(3)
                    };
                    vagtRapporter.Add(vagtRapport);
                }

                return vagtRapporter;


            }
        }

        public VagtRapport GetVagtRapportById(int id)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM VagtRapport WHERE VagtRapportId = @id";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@id", id);
                DbDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    VagtRapport vagtRapport = new VagtRapport
                    {
                        VagtRapportId = reader.GetInt32(0),
                        VagtId = reader.GetInt32(1),
                        BrugerId = reader.GetInt32(2),
                        Rapport = reader.GetString(3)
                    };
                    return vagtRapport;
                }

            }
            return null;

        }

        public void CreateVagtRapport(VagtRapport vagtRapport)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO VagtRapport (VagtId, BrugerId, Rapport) VALUES (@vagtId, @brugerId, @rapport)";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@vagtId", vagtRapport.VagtId);
                cmd.Parameters.AddWithValue("@brugerId", vagtRapport.BrugerId);
                cmd.Parameters.AddWithValue("@rapport", vagtRapport.Rapport);
                cmd.ExecuteNonQuery();
            }
        }


        public void UpdateVagtRapport(VagtRapport vagtRapport)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE VagtRapport SET Rapport = @rapport WHERE VagtRapportId = @id";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@rapport", vagtRapport.Rapport);
                cmd.Parameters.AddWithValue("@id", vagtRapport.VagtRapportId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteVagtRapport(int id)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM VagtRapport WHERE VagtRapportId = @id";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        
        // Tilføjet af Sofyane Amrhar: US12 (rapportliste og detaljeside)
        public List<RapportOversigt> GetAllRapportOversigt()
        {
            List<RapportOversigt> liste = new List<RapportOversigt>();

            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();

                // Rettet af Ahmad Jakob Meshal (US8/US11): StartTid i stedet for Dato (så klokkeslættet er rigtigt) og GodkendtAfAdmin med. Ikke godkendte står øverst.
                string sql = "SELECT r.VagtRapportId, v.Virksomhed, v.StartTid, b.Navn, r.Rapport, r.LaestAfAdmin, r.GodkendtAfAdmin FROM VagtRapport r JOIN vagter v ON r.vagtId = v.vagtId JOIN Bruger b ON r.BrugerId = b.BrugerId ORDER BY CASE WHEN r.GodkendtAfAdmin IS NULL THEN 0 ELSE 1 END, v.StartTid DESC";
                DbCommand cmd = conn.LavKommando(sql);
                DbDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    RapportOversigt rapport = new RapportOversigt
                    {
                        VagtRapportId = reader.GetInt32(0),
                        Virksomhed = reader.GetString(1),
                        StartTid = reader.GetDateTime(2),
                        MedarbejderNavn = reader.GetString(3),
                        Rapport = reader.GetString(4),
                        LaestAfAdmin = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        GodkendtAfAdmin = reader.IsDBNull(6) ? null : reader.GetDateTime(6) // US8: godkendt af admin?
                    };
                    liste.Add(rapport);
                }
            }

            return liste;
        }
        
        public RapportOversigt GetRapportOversigtById(int vagtRapportId)
        {
            RapportOversigt rapport = null;

            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT r.VagtRapportId, v.Virksomhed, v.StartTid, b.Navn, r.Rapport, r.LaestAfAdmin, r.GodkendtAfAdmin FROM VagtRapport r JOIN vagter v ON r.vagtId = v.vagtId JOIN Bruger b ON r.BrugerId = b.BrugerId WHERE r.VagtRapportId = @id"; // Rettet af Ahmad Jakob Meshal (US8)
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@id", vagtRapportId);
                DbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    rapport = new RapportOversigt
                    {
                        VagtRapportId = reader.GetInt32(0),
                        Virksomhed = reader.GetString(1),
                        StartTid = reader.GetDateTime(2),
                        MedarbejderNavn = reader.GetString(3),
                        Rapport = reader.GetString(4),
                        LaestAfAdmin = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        GodkendtAfAdmin = reader.IsDBNull(6) ? null : reader.GetDateTime(6) // US8: godkendt af admin?
                    };
                }
                
                
            }

            return rapport;
        }
        
        // Tilføjet af Sofyane Amrhar: US12 (markér rapport som læst)
        public void MarkRapportSomLaest(int vagtRapportId)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "UPDATE VagtRapport SET LaestAfAdmin = GETDATE() WHERE VagtRapportId = @id";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@id", vagtRapportId);
                cmd.ExecuteNonQuery();
            }
        }

        // Tilføjet af Ahmad Jakob Meshal: US8 (admin godkender rapporten, så kunden kan se den)
        public void GodkendRapport(int vagtRapportId)
        {
            using (DbConnection conn = _db.GetConnection()) // Åbner forbindelsen og lukker den til sidst
            {
                conn.Open(); // Forbinder til databasen
                string sql = "UPDATE VagtRapport SET GodkendtAfAdmin = GETDATE() WHERE VagtRapportId = @id AND GodkendtAfAdmin IS NULL"; // Sætter tidspunktet, hvis den ikke allerede er godkendt
                DbCommand cmd = conn.LavKommando(sql); // Laver kommandoen
                cmd.Parameters.AddWithValue("@id", vagtRapportId); // Rapportens nummer
                cmd.ExecuteNonQuery(); // Kører SQL'en
            }
        }
    }
}
