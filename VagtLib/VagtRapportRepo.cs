using Microsoft.Data.SqlClient;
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
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();

               // Rettet af Sofyane Amrhar; Valgt kolonner ved navn i stedet for *,
               // fordi kolonne 1 er vagtId (int) og ikke Rapport (Tekst)
                string sql = "SELECT VagtRapportId, VagtId, BrugerId, Rapport FROM VagtRapport";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    // Rettet af Sofyane Amrhar; Læser nu alle 4 kolonner i rækkefølge
                    // (VagtId og BrugerId blev ikke læst før, og rapport er kolonne 3)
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
            // Rettet af Sofyane Amrhar; Samme rettelse som i GetAllVagtRapport
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "SELECT VagtRapportId, VagtId, BrugerId, Rapport FROM VagtRapport WHERE VagtRapportId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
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
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO VagtRapport (VagtId, BrugerId, Rapport) VALUES (@vagtId, @brugerId, @rapport)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vagtId", vagtRapport.VagtId);
                cmd.Parameters.AddWithValue("@brugerId", vagtRapport.BrugerId);
                cmd.Parameters.AddWithValue("@rapport", vagtRapport.Rapport);
                cmd.ExecuteNonQuery();
            }
        }


        public void UpdateVagtRapport(VagtRapport vagtRapport)
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE VagtRapport SET Rapport = @rapport WHERE VagtRapportId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@rapport", vagtRapport.Rapport);
                cmd.Parameters.AddWithValue("@id", vagtRapport.VagtRapportId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteVagtRapport(int id)
       
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM VagtRapport WHERE VagtRapportId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        // Tilføjet af Sofyane Amrhar: US11, henter rapporter med virksomhed og medarbejdernavn

        public List<RapportOversigt> GetAllRapportOversigt()
        {
            List<RapportOversigt> oversigt = new List<RapportOversigt>();
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT r.VagtRapportId, v.Virksomhed, v.starttid, r.Rapport" +
                             "FROM VagtRapport r " +
                             "JOIN vagter v ON r.vagtId = v.vagtId" +
                             "JOIN Bruger b ON r.BrugerId = b.BrugerId" +
                             "ORDER BY v.starttid DESC";
                
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    RapportOversigt linje = new RapportOversigt
                    {
                        VagtRapportId = reader.GetInt32(0),
                        Virksomhed = reader.GetString(1),
                        StartTid = reader.GetDateTime(2),
                        MedarbejderNavn = reader.GetString(3),
                        Rapport = reader.GetString(4)
                    };
                    oversigt.Add(linje);
                }
                
            }
            return oversigt;
        }
    }
}
