using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace VagtLib
{
    public class TildeleVagtRepo : ITildeleVagtRepo
    {
        private readonly DBConnecter _db = new DBConnecter();
        public List<Vagt> HentMineVagter(int brugerId)
        {
            List<Vagt> liste = new List<Vagt>();
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT v.VagtId, v.StartTid, v.SlutTid, v.Adresse, v.KundensOpgaveBeskrivelse, v.Virksomhed, v.LSSbeskrivelse, v.Krav, v.AntalMedarbejder
                             FROM Vagter v
                             JOIN Tilmelding t ON v.VagtId = t.VagtId
                             WHERE t.BrugerId = @BrugerId
                             ORDER BY v.startTid";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@BrugerId", brugerId);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        liste.Add(new Vagt
                        {
                            VagtId = r.GetInt32(0),
                            StartTid = r.GetDateTime(1),
                            SlutTid = r.GetDateTime(2),
                            Adresse = r.GetString(3),
                            KundensOpgaveBeskrivelse = r.GetString(4),
                            Virksomhed = r.GetString(5),
                            LSSBeskrivelse = r.GetString(6),
                            Krav = r.GetString(7),
                            AntalMedarbejder = r.GetInt32(8)
                        });
                    }
                }

                return liste;
            }
        }
    }
}
