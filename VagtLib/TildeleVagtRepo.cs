using System.Data.Common;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace VagtLib
{
    public class TildeleVagtRepo : ITildeleVagtRepo
    {

        private readonly DBConnecter _db = new DBConnecter();
        public List<Vagt> HentMineVagter(int brugerId)
        {
            List<Vagt> liste = new List<Vagt>();
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT v.VagtId, v.Dato, v.StartTid, v.SlutTid, v.Adresse, v.KundensOpgaveBeskrivelse, v.Virksomhed, v.LSSbeskrivelse, v.Krav, v.AntalMedarbejder
                             FROM Vagter v
                             JOIN Tilmelding t ON v.VagtId = t.VagtId
                             LEFT JOIN VagtRapport vr ON vr.VagtId = v.VagtId AND vr.BrugerId = t.BrugerId
                             WHERE t.BrugerId = @BrugerId
                             AND vr.VagtRapportId IS NULL
                             ORDER BY v.startTid";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@BrugerId", brugerId);
                using (DbDataReader r = cmd.ExecuteReader())
                {

                    while (r.Read())
                    {
                        if (r.GetDateTime(3) < DateTime.Now)
                        {
                            liste.Add(new Vagt
                            {
                                VagtId = r.GetInt32(0),
                                Dato = r.GetDateTime(1),
                                StartTid = r.GetDateTime(2),
                                SlutTid = r.GetDateTime(3),
                                Adresse = r.GetString(4),
                                KundensOpgaveBeskrivelse = r.GetString(5),
                                Virksomhed = r.GetString(6),
                                LSSBeskrivelse = r.GetString(7),
                                Krav = r.GetString(8),
                                AntalMedarbejder = r.GetInt32(9)
                            });
                        }
                    }



                }

                return liste;
            }
        }
    }

}