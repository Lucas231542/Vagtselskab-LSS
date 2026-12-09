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
    }
}
