using System.Collections.Generic;
using System.Data.Common;

namespace VagtLib
{
    // Tilføjet af Sofyane Amrhar: US9 (medarbejder feedback fra kunde)
    public class FeedbackRepo : IFeedbackRepo
    {
        private readonly DBConnecter _db = new DBConnecter();

        public void Add(Feedback feedback)
        {
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Feedback (VagtRapportId, BrugerId, Tekst) VALUES (@rapportId, @brugerId, @tekst)";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@rapportId", feedback.VagtRapportId);
                cmd.Parameters.AddWithValue("@brugerId", feedback.BrugerId);
                cmd.Parameters.AddWithValue("@tekst", feedback.Tekst);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Feedback> GetByVagtRapportId(int vagtRapportId)
        {
            List<Feedback> liste = new List<Feedback>();
            using (DbConnection conn = _db.GetConnection())
            {
                conn.Open();
                string sql = "SELECT FeedbackId, VagtRapportId, BrugerId, Tekst, OprettetTidspunkt FROM Feedback WHERE VagtRapportId = @rapportId ORDER BY OprettetTidspunkt";
                DbCommand cmd = conn.LavKommando(sql);
                cmd.Parameters.AddWithValue("@rapportId", vagtRapportId);
                DbDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Feedback feedback = new Feedback
                    {
                        FeedbackId = reader.GetInt32(0),
                        VagtRapportId = reader.GetInt32(1),
                        BrugerId = reader.GetInt32(2),
                        Tekst = reader.GetString(3),
                        OprettetTidspunkt = reader.GetDateTime(4)
                    };
                    liste.Add(feedback);
                }
            }
            return liste;
        }
    }
}